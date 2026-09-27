using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Visits;

namespace RinconIndie.Api.IntegrationTests.TestInfrastructure.Fakes;

public sealed class FakeVisitRepository : IVisitRepository
{
    private Visit _visit = Visit.CreateNew();

    public Task<Visit> GetOrCreateAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_visit);

    public Task SaveAsync(Visit visit, CancellationToken cancellationToken)
    {
        _visit = visit;
        return Task.CompletedTask;
    }
}