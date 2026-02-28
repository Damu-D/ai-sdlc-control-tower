using Aegis.Application.Common.Interfaces;
using Aegis.Application.UseCases;
using Aegis.Worker.Services;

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
        _logger.LogInformation("Aegis Worker Started (V1 Robust Mode).");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var queue = scope.ServiceProvider.GetRequiredService<IJobQueue>();
                    var jobProcessor = scope.ServiceProvider.GetRequiredService<IJobProcessor>();
                    
                    var job = await queue.DequeueAsync<PrAnalysisJob>("pr-analysis");

                    if (job != null)
                    {
                        // Use the robust Job Processor
                        await jobProcessor.ProcessJobAsync($"pr-{job.PrId}", async () => 
                        {
                            var analysisUseCase = scope.ServiceProvider.GetRequiredService<AnalysisUseCase>();
                            await analysisUseCase.ExecuteAsync(job.PrId);
                        });
                    }
                    else
                    {
                        await Task.Delay(1000, stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Worker Loop");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
