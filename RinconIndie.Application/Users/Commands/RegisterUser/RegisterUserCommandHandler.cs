using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Domain.Users;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Commands.RegisterUser;

public sealed class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<RegisterUserCommand, ErrorOr<RegisterUserResult>>
{
    public async Task<ErrorOr<RegisterUserResult>> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var existingUser = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser is not null)
        {
            return Error.Conflict(description: "El usuario ya existe");
        }

        var passwordHash = passwordHasher.Hash(request.Password);

        var user = User.Register(
            request.Username,
            request.Email,
            request.FirstName,
            request.LastName,
            request.BirthDate,
            request.FavoriteGenre,
            passwordHash);

        await userRepository.AddAsync(user, cancellationToken);

        return new RegisterUserResult(user.Id, user.Username, user.Email);
    }
}