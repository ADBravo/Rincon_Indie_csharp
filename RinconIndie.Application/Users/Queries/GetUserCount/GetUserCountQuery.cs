using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Queries.GetUserCount;

public sealed record GetUserCountQuery : IRequest<ErrorOr<int>>;