using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Visits.Queries.GetVisitCount;

public sealed class GetVisitCountQueryHandler(IVisitRepository visitRepository)
    : IRequestHandler<GetVisitCountQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(
        GetVisitCountQuery request,
        CancellationToken cancellationToken)
    {
        var visit = await visitRepository.GetOrCreateAsync(cancellationToken);
        return visit.Count;
    }
}