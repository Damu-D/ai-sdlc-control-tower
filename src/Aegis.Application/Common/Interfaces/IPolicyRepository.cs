using Aegis.Domain.Entities;

namespace Aegis.Application.Common.Interfaces;

public interface IPolicyRepository
{
    Task<List<Policy>> GetActivePoliciesAsync(Guid? repositoryId);
}
