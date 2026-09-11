using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Visits.Queries.GetVisitCount;

public sealed record GetVisitCountQuery : IRequest<ErrorOr<int>>;