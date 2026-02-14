using Aegis.Domain.Entities;

namespace Aegis.Application.Common.Interfaces;

public interface IIncidentRepository
{
    Task<List<Incident>> GetActiveIncidentsAsync();
    Task AddAsync(Incident incident);
}
