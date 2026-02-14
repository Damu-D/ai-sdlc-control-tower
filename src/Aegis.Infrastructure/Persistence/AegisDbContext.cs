using Aegis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aegis.Infrastructure.Persistence;

public class AegisDbContext : DbContext
{
    public AegisDbContext(DbContextOptions<AegisDbContext> options) : base(options) { }

    public DbSet<PullRequest> PullRequests { get; set; }
    public DbSet<Repository> Repositories { get; set; }
    public DbSet<Policy> Policies { get; set; }
    public DbSet<ScanResult> ScanResults { get; set; }
    public DbSet<Incident> Incidents { get; set; }
    public DbSet<IncidentCodeArea> IncidentCodeAreas { get; set; }
    public DbSet<CoverageMap> CoverageMaps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<PullRequest>()
            .HasMany(pr => pr.ScanResults)
            .WithOne(sr => sr.PullRequest)
            .HasForeignKey(sr => sr.PullRequestId);
            
        modelBuilder.Entity<Incident>()
            .HasMany(i => i.AffectedAreas)
            .WithOne()
            .HasForeignKey(a => a.IncidentId);
    }
}
