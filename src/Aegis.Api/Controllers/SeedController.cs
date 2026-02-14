using Aegis.Domain.Entities;
using Aegis.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace Aegis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly AegisDbContext _context;

    public SeedController(AegisDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Seed()
    {
        if (_context.Policies.Any()) return Ok("Already seeded");

        var policies = new List<Policy>
        {
            new Policy { Name = "Block Critical Risk", Description = "Blocks any PR with Critical risk level", Global = true },
            new Policy { Name = "Require 2 Approvals", Description = "Requires 2 reviews for High risk PRs", Global = true }
        };

        var incidents = new List<Incident>
        {
            new Incident 
            { 
                Title = "Auth Service Latency", 
                Severity = "High",
                AffectedAreas = new List<IncidentCodeArea> 
                { 
                    new IncidentCodeArea { RepoName = "auth-service", FilePathPattern = "src/Auth/*" } 
                }
            }
        };

        await _context.Policies.AddRangeAsync(policies);
        await _context.Incidents.AddRangeAsync(incidents);
        await _context.SaveChangesAsync();

        return Ok("Seeded successfully");
    }
}
