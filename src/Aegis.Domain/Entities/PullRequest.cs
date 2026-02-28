using Aegis.Domain.Common;

namespace Aegis.Domain.Entities;

public class PullRequest : BaseEntity
{
    public Guid RepositoryId { get; set; }
    public Repository? Repository { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public string BaseBranch { get; set; } = string.Empty;
    public int Number { get; set; }
    public string PlatformId { get; set; } = string.Empty; // GitHub PR Node ID
    public string HeadSha { get; set; } = string.Empty;
    public string BaseSha { get; set; } = string.Empty;
    
    public string Status { get; set; } = "Open"; // Open, Closed, Merged
    
    // Risk Analysis
    public double RiskScore { get; set; }
    public string RiskLevel { get; set; } = "Low"; // Low, Medium, High, Critical
    public List<string> RiskFactors { get; set; } = new();
    
    public ICollection<ScanResult> ScanResults { get; set; } = new List<ScanResult>();
}
