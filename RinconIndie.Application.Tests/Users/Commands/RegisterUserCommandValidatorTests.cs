using FluentAssertions;
using RinconIndie.Application.Users.Commands.RegisterUser;
using Xunit;

namespace RinconIndie.Application.Tests.Users.Commands;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    private static RegisterUserCommand CreateValidCommand() => new(
        "GamerPro123",
        "usuario@example.com",
        "Juan",
        "Pérez",
        new DateTime(1990, 5, 15),
        "Aventura",
        "MiClaveSegura123");

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveErrors()
    {
        // Arrange
        var command = CreateValidCommand();

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("correo-sin-arroba.com")]
    [InlineData("correo@")]
    public void Validate_WhenEmailIsInvalid_ShouldHaveError(string invalidEmail)
    {
        // Arrange
        var command = CreateValidCommand() with { Email = invalidEmail };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterUserCommand.Email));
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("abcd")]
    public void Validate_WhenPasswordIsTooShort_ShouldHaveError(string invalidPassword)
    {
        // Arrange
        var command = CreateValidCommand() with { Password = invalidPassword };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterUserCommand.Password));
    }

    [Fact]
    public void Validate_WhenUsernameIsEmpty_ShouldHaveError()
    {
        // Arrange
        var command = CreateValidCommand() with { Username = "" };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RegisterUserCommand.Username));
    }
}