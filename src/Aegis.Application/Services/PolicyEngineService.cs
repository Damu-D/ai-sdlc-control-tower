using Aegis.Application.Common.Interfaces;
using Aegis.Application.Common.Models;
using Aegis.Domain.Entities;

namespace Aegis.Application.Services;

public class PolicyEngineService
{
    private readonly IPolicyRepository _policyRepository;

    public PolicyEngineService(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public async Task<PolicyEvaluationResult> EvaluateAsync(PullRequest pr, RiskAnalysisResult risk)
    {
        var result = new PolicyEvaluationResult();
        var policies = await _policyRepository.GetActivePoliciesAsync(pr.RepositoryId);

        foreach (var policy in policies)
        {
            // MVP: Hardcoded policy logic based on Policy Name/Description mock
            // In real world: Parse YAML 'Definition'
            
            if (policy.Name == "Block Critical Risk" && risk.Level == "Critical")
            {
                result.Passed = false;
                result.FailedPolicies.Add(policy.Name);
            }
            
            if (policy.Name == "Require 2 Approvals" && risk.Level == "High")
            {
                // Stub: Check PR approvals (assume 0 for now in MVP unless mocked)
                result.Passed = false;
                result.FailedPolicies.Add($"{policy.Name} (Current: 0)");
            }
        }

        if (result.FailedPolicies.Count == 0)
        {
            result.Summary = "All policies passed.";
        }
        else
        {
            result.Summary = $"Failed {result.FailedPolicies.Count} policies.";
        }

        return result;
    }
}
