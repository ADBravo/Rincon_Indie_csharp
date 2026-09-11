using FluentAssertions;
using RinconIndie.Application.Emails.Commands.SendContactEmail;
using Xunit;

namespace RinconIndie.Application.Tests.Emails.Commands;

public class SendContactEmailCommandValidatorTests
{
    private readonly SendContactEmailCommandValidator _validator = new();

    private static SendContactEmailCommand CreateValidCommand() => new(
        "Juan Pérez",
        "juan@example.com",
        "Consulta",
        "Mensaje de prueba");

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveErrors()
    {
        var result = _validator.Validate(CreateValidCommand());

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenNameIsEmpty_ShouldHaveError()
    {
        var command = CreateValidCommand() with { Name = "" };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SendContactEmailCommand.Name));
    }

    [Theory]
    [InlineData("")]
    [InlineData("correo-invalido")]
    public void Validate_WhenEmailIsInvalid_ShouldHaveError(string invalidEmail)
    {
        var command = CreateValidCommand() with { Email = invalidEmail };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SendContactEmailCommand.Email));
    }

    [Fact]
    public void Validate_WhenSubjectIsEmpty_ShouldHaveError()
    {
        var command = CreateValidCommand() with { Subject = "" };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SendContactEmailCommand.Subject));
    }

    [Fact]
    public void Validate_WhenMessageIsEmpty_ShouldHaveError()
    {
        var command = CreateValidCommand() with { Message = "" };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(SendContactEmailCommand.Message));
    }
}