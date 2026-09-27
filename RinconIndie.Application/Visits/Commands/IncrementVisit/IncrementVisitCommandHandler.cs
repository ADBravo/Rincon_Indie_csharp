using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Visits.Commands.IncrementVisit;

public sealed class IncrementVisitCommandHandler(IVisitRepository visitRepository)
    : IRequestHandler<IncrementVisitCommand, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(
        IncrementVisitCommand request,
        CancellationToken cancellationToken)
    {
        var visit = await visitRepository.GetOrCreateAsync(cancellationToken);

        visit.Increment();

        await visitRepository.SaveAsync(visit, cancellationToken);

        return visit.Count;
    }
}