using RinconIndie.Application.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Commands.LoginUser;

public sealed class LoginUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator)
    : IRequestHandler<LoginUserCommand, ErrorOr<LoginUserResult>>
{
    public async Task<ErrorOr<LoginUserResult>> Handle(
        LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            return Error.NotFound(description: "Usuario no encontrado");
        }

        var isPasswordValid = passwordHasher.Verify(request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            return Error.Unauthorized(description: "Credenciales inválidas");
        }

        var token = jwtTokenGenerator.GenerateToken(user);

        return new LoginUserResult(token, user.Id, user.Username, user.Email);
    }
}