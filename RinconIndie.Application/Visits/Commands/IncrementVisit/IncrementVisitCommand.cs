using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Visits.Commands.IncrementVisit;

public sealed record IncrementVisitCommand : IRequest<ErrorOr<int>>;