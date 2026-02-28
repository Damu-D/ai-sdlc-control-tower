using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Aegis.Worker.Services;

public interface IJobProcessor
{
    Task ProcessJobAsync(string jobId, Func<Task> action);
}

public class LocalJobProcessor : IJobProcessor
{
    private readonly ILogger<LocalJobProcessor> _logger;
    private readonly ConcurrentDictionary<string, int> _retryCounts = new();
    private const int MaxRetries = 3;

    public LocalJobProcessor(ILogger<LocalJobProcessor> logger)
    {
        _logger = logger;
    }

    public async Task ProcessJobAsync(string jobId, Func<Task> action)
    {
        int attempts = 0;
        while (attempts < MaxRetries)
        {
            try
            {
                attempts++;
                _logger.LogInformation($"[Job {jobId}] Attempt {attempts}/{MaxRetries} started.");
                
                // idempotency check would go here (Redis request tracking)
                
                await action();
                
                _logger.LogInformation($"[Job {jobId}] Success.");
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Job {jobId}] Failed attempt {attempts}.");
                
                if (attempts >= MaxRetries)
                {
                    // Dead Letter Queue logic here
                    _logger.LogError($"[Job {jobId}] Moved to Dead Letter Queue after {MaxRetries} failures.");
                    throw; // Or swallow if DLQ handled
                }

                // Exponential Backoff
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempts)));
            }
        }
    }
}
