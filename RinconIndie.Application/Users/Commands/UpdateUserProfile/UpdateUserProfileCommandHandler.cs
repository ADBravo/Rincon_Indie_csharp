using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Commands.UpdateUserProfile;

public sealed class UpdateUserProfileCommandHandler(IUserRepository userRepository)
    : IRequestHandler<UpdateUserProfileCommand, ErrorOr<UpdateUserProfileResult>>
{
    public async Task<ErrorOr<UpdateUserProfileResult>> Handle(
        UpdateUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(description: "Perfil no encontrado");
        }

        user.UpdateProfile(
            request.Username,
            request.FirstName,
            request.LastName,
            request.BirthDate,
            request.FavoriteGenre);

        await userRepository.UpdateAsync(user, cancellationToken);

        return new UpdateUserProfileResult(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.BirthDate,
            user.FavoriteGenre);
    }
}