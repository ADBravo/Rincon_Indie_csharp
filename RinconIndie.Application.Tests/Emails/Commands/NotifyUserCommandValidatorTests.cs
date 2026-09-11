using FluentAssertions;
using RinconIndie.Application.Emails.Commands.NotifyUser;
using Xunit;

namespace RinconIndie.Application.Tests.Emails.Commands;

public class NotifyUserCommandValidatorTests
{
    private readonly NotifyUserCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenEmailIsValid_ShouldNotHaveErrors()
    {
        var result = _validator.Validate(new NotifyUserCommand("usuario@example.com"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("correo-sin-formato")]
    public void Validate_WhenEmailIsInvalid_ShouldHaveError(string invalidEmail)
    {
        var result = _validator.Validate(new NotifyUserCommand(invalidEmail));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(NotifyUserCommand.Email));
    }
}