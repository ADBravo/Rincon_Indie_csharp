using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Queries.GetUserProfile;

public sealed class GetUserProfileQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetUserProfileQuery, ErrorOr<UserProfileResult>>
{
    public async Task<ErrorOr<UserProfileResult>> Handle(
        GetUserProfileQuery request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(description: "Perfil no encontrado");
        }

        return new UserProfileResult(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.BirthDate,
            user.FavoriteGenre);
    }
}