using FluentAssertions;
using RinconIndie.Application.Comments.Commands.CreateComment;
using Xunit;

namespace RinconIndie.Application.Tests.Comments.Commands;

public class CreateCommentCommandValidatorTests
{
    private readonly CreateCommentCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenTextIsProvided_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new CreateCommentCommand("Un comentario válido", "user-id-123", Image: null);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_WhenTextIsEmptyOrWhitespace_ShouldHaveError(string invalidText)
    {
        // Arrange
        var command = new CreateCommentCommand(invalidText, "user-id-123", Image: null);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateCommentCommand.Text));
    }
}