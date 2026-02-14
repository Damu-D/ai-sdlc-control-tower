using Aegis.Domain.Common;

namespace Aegis.Domain.Entities;

public class Incident : BaseEntity
{
    public string ExternalId { get; set; } = string.Empty; // PagerDuty/Jira ID
    public string Source { get; set; } = "PagerDuty";
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = "Active"; // Active, Resolved
    public string Severity { get; set; } = "High";
    
    public ICollection<IncidentCodeArea> AffectedAreas { get; set; } = new List<IncidentCodeArea>();
}

public class IncidentCodeArea : BaseEntity
{
    public Guid IncidentId { get; set; }
    public string ServiceName { get; set; } = string.Empty; // e.g. "AuthService"
    public string RepoName { get; set; } = string.Empty; 
    public string FilePathPattern { get; set; } = string.Empty; // e.g. "src/Auth/*"
}
