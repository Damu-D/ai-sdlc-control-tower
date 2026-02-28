using Aegis.Application.Common.Interfaces;
using Aegis.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Aegis.Api.Services;

public class OutboxDispatcher : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxDispatcher> _logger;

    public OutboxDispatcher(IServiceProvider serviceProvider, ILogger<OutboxDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Dispatcher Started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AegisDbContext>();
                    var jobQueue = scope.ServiceProvider.GetRequiredService<IJobQueue>();

                    // Fetch unprocessed messages
                    var messages = await dbContext.OutboxMessages
                        .Where(m => m.ProcessedAt == null)
                        .OrderBy(m => m.CreatedAt)
                        .Take(10) // Batch size
                        .ToListAsync(stoppingToken);

                    foreach (var message in messages)
                    {
                        try
                        {
                            // In V1, we assume all are PR analysis jobs for simplicity, 
                            // or Parse Type to determine Queue.
                            if (message.Type == "GitHubEvent")
                            {
                                // Simple extraction of PrId from Payload would happen here or in Worker.
                                // For now, we push the Raw Payload to a "webhook-events" queue
                                // OR deserialise enough to get PrId.
                                
                                // Optimization: Just queue a "ProcessOutboxMessage" job with the MessageId
                                // But to stick to existing Worker patterns:
                                await jobQueue.EnqueueAsync("webhook-events", new { MessageId = message.Id });
                            }

                            message.ProcessedAt = DateTime.UtcNow;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Failed to dispatch message {message.Id}");
                            message.Error = ex.Message;
                        }
                    }

                    if (messages.Any())
                    {
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                    else
                    {
                        await Task.Delay(1000, stoppingToken); // Backoff if empty
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Outbox Dispatcher");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
