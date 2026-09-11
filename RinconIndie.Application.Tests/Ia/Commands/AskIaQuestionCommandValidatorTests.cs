using FluentAssertions;
using RinconIndie.Application.Ia.Commands.AskIaQuestion;
using Xunit;

namespace RinconIndie.Application.Tests.Ia.Commands;

public class AskIaQuestionCommandValidatorTests
{
    private readonly AskIaQuestionCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenQueryIsProvided_ShouldNotHaveErrors()
    {
        var result = _validator.Validate(new AskIaQuestionCommand("¿Qué juegos indie recomiendas?"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WhenQueryIsEmptyOrWhitespace_ShouldHaveError(string invalidQuery)
    {
        var result = _validator.Validate(new AskIaQuestionCommand(invalidQuery));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(AskIaQuestionCommand.Query));
    }
}