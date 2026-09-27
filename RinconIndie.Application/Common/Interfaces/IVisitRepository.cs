using RinconIndie.Domain.Visits;

namespace RinconIndie.Application.Common.Interfaces;

public interface IVisitRepository
{
    Task<Visit> GetOrCreateAsync(CancellationToken cancellationToken);
    Task SaveAsync(Visit visit, CancellationToken cancellationToken);
}