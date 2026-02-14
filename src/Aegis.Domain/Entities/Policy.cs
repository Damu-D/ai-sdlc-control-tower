using Aegis.Domain.Common;

namespace Aegis.Domain.Entities;

public class Policy : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Policy-as-Code (YAML)
    public string Definition { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    
    // Enforcement Scope
    public bool Global { get; set; } = false;
    public Guid? TargetRepositoryId { get; set; }
}
