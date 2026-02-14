using Aegis.Domain.Common;

namespace Aegis.Domain.Entities;

public class Repository : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string PlatformId { get; set; } = string.Empty; // e.g. GitHub Repository ID
    
    // Settings
    public bool RequiresSast { get; set; }
    public bool RequiresDependencyScan { get; set; }
    public bool RequiresSecretScan { get; set; }
    
    // Sensitivity
    public bool IsHighRisk { get; set; }
    public string DataClassification { get; set; } = "Internal"; // Public, Internal, Restricted
}
