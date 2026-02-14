using Aegis.Domain.Common;

namespace Aegis.Domain.Entities;

public class ScanResult : BaseEntity
{
    public Guid PullRequestId { get; set; }
    public PullRequest? PullRequest { get; set; }
    
    public string ToolName { get; set; } = string.Empty; // CodeQL, Gitleaks, etc.
    public string Status { get; set; } = "Pending"; // Pending, Running, Completed, Failed
    public string Outcome { get; set; } = "Pass"; // Pass, Fail, Warn
    
    public string Details { get; set; } = string.Empty; // JSON or Text summary
    public string EvidenceUrl { get; set; } = string.Empty;
}
