using Aegis.Application.Common.Interfaces;
using Aegis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aegis.Infrastructure.Persistence.Repositories;

public class EfIncidentRepository : IIncidentRepository
{
    private readonly AegisDbContext _context;

    public EfIncidentRepository(AegisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Incident>> GetActiveIncidentsAsync()
    {
        return await _context.Incidents
            .Include(i => i.AffectedAreas)
            .Where(i => i.Status == "Active")
            .ToListAsync();
    }

    public async Task AddAsync(Incident incident)
    {
        await _context.Incidents.AddAsync(incident);
        await _context.SaveChangesAsync();
    }
}
