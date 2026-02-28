using Aegis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aegis.Infrastructure.Persistence;

public class AegisDbContext : DbContext
{
    public AegisDbContext(DbContextOptions<AegisDbContext> options) : base(options) { }

    public DbSet<PullRequest> PullRequests { get; set; }
    public DbSet<Repository> Repositories { get; set; }
    public DbSet<GitHubEvent> GitHubEvents { get; set; }
    public DbSet<OutboxMessage> OutboxMessages { get; set; } // V1 Reliability
    public DbSet<IncidentCodeArea> IncidentCodeAreas { get; set; }
    public DbSet<CoverageMap> CoverageMaps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // V1: Idempotency
        modelBuilder.Entity<GitHubEvent>()
            .HasIndex(e => e.DeliveryId)
            .IsUnique();
            
        // V1: Outbox Index
        modelBuilder.Entity<OutboxMessage>()
            .HasIndex(m => m.ProcessedAt);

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
