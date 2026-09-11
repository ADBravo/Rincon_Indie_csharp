using ErrorOr;
using MediatR;

namespace RinconIndie.Application.Users.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string Username,
    string Email,
    string FirstName,
    string LastName,
    DateTime BirthDate,
    string FavoriteGenre,
    string Password) : IRequest<ErrorOr<RegisterUserResult>>;

public sealed record RegisterUserResult(string Id, string Username, string Email);