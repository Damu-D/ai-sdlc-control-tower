using Aegis.Application.Common.Interfaces;
using Aegis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aegis.Infrastructure.Persistence.Repositories;

public class EfPolicyRepository : IPolicyRepository
{
    private readonly AegisDbContext _context;

    public EfPolicyRepository(AegisDbContext context)
    {
        _context = context;
    }

    public async Task<List<Policy>> GetActivePoliciesAsync(Guid? repositoryId)
    {
        var query = _context.Policies.AsQueryable();
        
        if (repositoryId.HasValue)
        {
            query = query.Where(p => p.Global || p.TargetRepositoryId == repositoryId);
        }
        else
        {
            query = query.Where(p => p.Global);
        }

        return await query.Where(p => p.IsActive).ToListAsync();
    }
}
