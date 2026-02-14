using Aegis.Application.Common.Interfaces;
using Aegis.Application.UseCases;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<Worker> _logger;

    public Worker(IServiceProvider serviceProvider, ILogger<Worker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Aegis Worker Started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var queue = scope.ServiceProvider.GetRequiredService<IJobQueue>();
                    var job = await queue.DequeueAsync<PrAnalysisJob>("pr-analysis");

                    if (job != null)
                    {
                        _logger.LogInformation($"Processing Job for PR {job.PrId}");
                        var analysisUseCase = scope.ServiceProvider.GetRequiredService<AnalysisUseCase>();
                        await analysisUseCase.ExecuteAsync(job.PrId);
                    }
                    else
                    {
                        await Task.Delay(1000, stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing job");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
