using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Queries.GetUserCount;

public sealed class GetUserCountQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetUserCountQuery, ErrorOr<int>>
{
    public async Task<ErrorOr<int>> Handle(
        GetUserCountQuery request,
        CancellationToken cancellationToken)
    {
        return await userRepository.CountAsync(cancellationToken);
    }
}