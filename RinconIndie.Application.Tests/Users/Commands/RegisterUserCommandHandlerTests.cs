using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Users.Commands.RegisterUser;
using RinconIndie.Domain.Users;
using Xunit;

namespace RinconIndie.Application.Tests.Users.Commands;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _handler = new RegisterUserCommandHandler(
            _userRepositoryMock.Object,
            _passwordHasherMock.Object);
    }

    [Fact]
    public async Task Handle_WhenEmailDoesNotExist_ShouldRegisterUserSuccessfully()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "GamerPro123",
            "usuario@example.com",
            "Juan",
            "Pérez",
            new DateTime(1990, 5, 15),
            "Aventura",
            "MiClaveSegura123");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(h => h.Hash(command.Password))
            .Returns("hashed-password");

        _userRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User user, CancellationToken _) =>
            {
                user.AssignId("generated-id-123");
                return user;
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be("generated-id-123");
        result.Value.Username.Should().Be("GamerPro123");
        result.Value.Email.Should().Be("usuario@example.com");

        _userRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenEmailAlreadyExists_ShouldReturnConflictError()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "GamerPro123",
            "usuario@example.com",
            "Juan",
            "Pérez",
            new DateTime(1990, 5, 15),
            "Aventura",
            "MiClaveSegura123");

        var existingUser = User.Register(
            "OtroUsuario",
            command.Email,
            "Otro",
            "Usuario",
            new DateTime(1985, 1, 1),
            "RPG",
            "otro-hash");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorOr.ErrorType.Conflict);
        result.FirstError.Description.Should().Be("El usuario ya existe");

        _userRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}