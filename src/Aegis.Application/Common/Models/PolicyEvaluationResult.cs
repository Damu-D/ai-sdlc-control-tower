namespace Aegis.Application.Common.Models;

public class PolicyEvaluationResult
{
    public bool Passed { get; set; } = true;
    public List<string> FailedPolicies { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
}
