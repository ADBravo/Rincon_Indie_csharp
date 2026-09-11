using ErrorOr;
using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Users.Commands.LoginUser;
using RinconIndie.Domain.Users;
using Xunit;

namespace RinconIndie.Application.Tests.Users.Commands;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock = new();
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        _handler = new LoginUserCommandHandler(
            _userRepositoryMock.Object,
            _passwordHasherMock.Object,
            _jwtTokenGeneratorMock.Object);
    }

    private static User CreateTestUser(string email, string passwordHash)
    {
        var user = User.Register(
            "GamerPro123",
            email,
            "Juan",
            "Pérez",
            new DateTime(1990, 5, 15),
            "Aventura",
            passwordHash);

        user.AssignId("user-id-123");
        return user;
    }

    [Fact]
    public async Task Handle_WhenCredentialsAreValid_ShouldReturnToken()
    {
        // Arrange
        var command = new LoginUserCommand("usuario@example.com", "MiClaveSegura123");
        var existingUser = CreateTestUser(command.Email, "hashed-password");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        _passwordHasherMock
            .Setup(h => h.Verify(command.Password, existingUser.PasswordHash))
            .Returns(true);

        _jwtTokenGeneratorMock
            .Setup(j => j.GenerateToken(existingUser))
            .Returns("fake-jwt-token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Token.Should().Be("fake-jwt-token");
        result.Value.Id.Should().Be("user-id-123");
        result.Value.Email.Should().Be(command.Email);
    }

    [Fact]
    public async Task Handle_WhenEmailDoesNotExist_ShouldReturnNotFoundError()
    {
        // Arrange
        var command = new LoginUserCommand("noexiste@example.com", "cualquierclave");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);

        _jwtTokenGeneratorMock.Verify(
            j => j.GenerateToken(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenPasswordIsIncorrect_ShouldReturnUnauthorizedError()
    {
        // Arrange
        var command = new LoginUserCommand("usuario@example.com", "claveIncorrecta");
        var existingUser = CreateTestUser(command.Email, "hashed-password");

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        _passwordHasherMock
            .Setup(h => h.Verify(command.Password, existingUser.PasswordHash))
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.Unauthorized);

        _jwtTokenGeneratorMock.Verify(
            j => j.GenerateToken(It.IsAny<User>()),
            Times.Never);
    }
}