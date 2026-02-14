using Aegis.Application.Common.Interfaces;
using Aegis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aegis.Infrastructure.Persistence.Repositories;

public class EfPrRepository : IPrRepository
{
    private readonly AegisDbContext _context;

    public EfPrRepository(AegisDbContext context)
    {
        _context = context;
    }

    public async Task<PullRequest?> GetByPlatformIdAsync(string platformId)
    {
        return await _context.PullRequests
            .Include(pr => pr.ScanResults)
            .FirstOrDefaultAsync(pr => pr.PlatformId == platformId);
    }

    public async Task<PullRequest?> GetByIdAsync(Guid id)
    {
        return await _context.PullRequests
            .Include(pr => pr.ScanResults)
            .FirstOrDefaultAsync(pr => pr.Id == id);
    }

    public async Task AddAsync(PullRequest pr)
    {
        await _context.PullRequests.AddAsync(pr);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PullRequest pr)
    {
        _context.PullRequests.Update(pr);
        await _context.SaveChangesAsync();
    }
}
