using Aegis.Application.Common.Interfaces;
using Aegis.Domain.Entities;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Aegis.Application.UseCases;

public class WebhookUseCase
{
    private readonly IPrRepository _prRepository;
    private readonly IJobQueue _jobQueue;
    private readonly ILogger<WebhookUseCase> _logger;

    public WebhookUseCase(IPrRepository prRepository, IJobQueue jobQueue, ILogger<WebhookUseCase> logger)
    {
        _prRepository = prRepository;
        _jobQueue = jobQueue;
        _logger = logger;
    }

    public async Task HandleAsync(string eventType, string payload)
    {
        if (eventType == "pull_request")
        {
            var json = JsonDocument.Parse(payload);
            var action = json.RootElement.GetProperty("action").GetString();
            
            if (action == "opened" || action == "synchronize" || action == "reopened")
            {
                var prNode = json.RootElement.GetProperty("pull_request");
                var platformId = prNode.GetProperty("node_id").GetString() ?? "";
                
                var pr = await _prRepository.GetByPlatformIdAsync(platformId);
                if (pr == null)
                {
                    pr = new PullRequest
                    {
                        PlatformId = platformId,
                        Title = prNode.GetProperty("title").GetString() ?? "",
                        Number = prNode.GetProperty("number").GetInt32(),
                        RepositoryId = Guid.NewGuid() // simplified for MVP - should fetch Repo
                    };
                    await _prRepository.AddAsync(pr);
                }
                
                // Enqueue for analysis
                await _jobQueue.EnqueueAsync("pr-analysis", new PrAnalysisJob { PrId = pr.Id });
                _logger.LogInformation($"Queued analysis for PR {pr.Id}");
            }
        }
    }
}

public class PrAnalysisJob
{
    public Guid PrId { get; set; }
}
