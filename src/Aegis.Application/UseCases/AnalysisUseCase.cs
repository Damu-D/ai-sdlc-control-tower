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
        
        // 3. Policy Decision
        string conclusion = "success"; // success, failure, neutral, cancelled, timed_out, action_required
        string summary = $"Risk Score: {riskResult.Score}/100 ({riskResult.Level})";
        
        if (riskResult.Score >= 80) 
        {
            conclusion = "failure";
            summary += "\n\n❌ **BLOCKED**: Risk level is CRITICAL. Requires 2 senior approvals.";
        }
        else if (riskResult.Score >= 50)
        {
            conclusion = "neutral";
            summary += "\n\n⚠️ **WARNING**: High risk detected. Manual review recommended.";
        }
        else
        {
            summary += "\n\n✅ **APPROVED**: Automated checks passed.";
        }

        // 4. Update GitHub Check
        await _gitHubService.PostCheckRunAsync(
            pr.Repository!.Owner, 
            pr.Repository.Name,
            pr.HeadSha,
            "completed",
            conclusion,
            summary);
        
        await _gitHubService.PostCommentAsync(pr.Repository.Owner, pr.Repository.Name, pr.Number, $"## Aegis Analysis Complete\n{summary}");
        
        pr.Status = conclusion == "failure" ? "Blocked" : "Analyzed";
        await _prRepository.UpdateAsync(pr);
        _logger.LogInformation($"Completed analysis for PR {prId}. Result: {conclusion}");
    }
}
