using Aegis.Domain.Entities;

namespace Aegis.Application.Common.Interfaces;

public interface IPrRepository
{
    Task<PullRequest?> GetByPlatformIdAsync(string platformId);
    Task<PullRequest?> GetByIdAsync(Guid id);
    Task AddAsync(PullRequest pr);
    Task UpdateAsync(PullRequest pr);
}
