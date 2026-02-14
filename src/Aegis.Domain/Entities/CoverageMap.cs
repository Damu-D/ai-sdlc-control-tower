using Aegis.Domain.Common;

namespace Aegis.Domain.Entities;

public class CoverageMap : BaseEntity
{
    public Guid RepositoryId { get; set; }
    public string Branch { get; set; } = string.Empty;
    public string CommitHash { get; set; } = string.Empty;
    
    public ICollection<FileCoverage> Files { get; set; } = new List<FileCoverage>();
}

public class FileCoverage : BaseEntity
{
    public Guid CoverageMapId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public List<string> CoveringTestIds { get; set; } = new(); // List of Test FQN
}
