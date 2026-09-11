using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Commands.LoginUser;

public sealed record LoginUserCommand(string Email, string Password)
    : IRequest<ErrorOr<LoginUserResult>>;

public sealed record LoginUserResult(string Token, string Id, string Username, string Email);