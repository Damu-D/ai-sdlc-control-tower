using Aegis.Application.Common.Interfaces;
using Aegis.Application.Services;
using Aegis.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Aegis.Application.UseCases;

public class AnalysisUseCase
{
    private readonly IPrRepository _prRepository;
    private readonly IGitHubService _gitHubService;
    private readonly RiskService _riskService;
    private readonly PolicyEngineService _policyEngine;
    private readonly ILogger<AnalysisUseCase> _logger;

    public AnalysisUseCase(
        IPrRepository prRepository,
        IGitHubService gitHubService,
        RiskService riskService,
        PolicyEngineService policyEngine,
        ILogger<AnalysisUseCase> logger)
    {
        _prRepository = prRepository;
        _gitHubService = gitHubService;
        _riskService = riskService;
        _policyEngine = policyEngine;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid prId)
    {
        _logger.LogInformation($"Starting analysis for PR {prId}");
        
        var pr = await _prRepository.GetByIdAsync(prId);
        if (pr == null) return;

        // 1. Fetch Context
        var changedFiles = await _gitHubService.GetChangedFilesAsync(pr);
        
        // 2. Risk Analysis
        var riskResult = await _riskService.AnalyzeRiskAsync(pr, changedFiles);
        pr.RiskScore = riskResult.Score;
        pr.RiskLevel = riskResult.Level;
        pr.RiskFactors = riskResult.RiskFactors;
        
        // 3. Policy Check
        // await _policyEngine.EvaluateAsync(pr, riskResult); -- (To be added to PR entity or separate result)
        
        // 4. Update GitHub
        await _gitHubService.PostCommentAsync(pr, $"## Aegis Analysis\nRisk Score: {pr.RiskScore} ({pr.RiskLevel})"); // simplified
        
        await _prRepository.UpdateAsync(pr);
        _logger.LogInformation($"Completed analysis for PR {prId}");
    }
}
