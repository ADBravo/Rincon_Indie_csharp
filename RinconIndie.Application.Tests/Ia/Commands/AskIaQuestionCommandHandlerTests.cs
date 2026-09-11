using ErrorOr;
using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Ia.Commands.AskIaQuestion;
using Xunit;

namespace RinconIndie.Application.Tests.Ia.Commands;

public class AskIaQuestionCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenIaServiceRespondsSuccessfully_ShouldReturnAnswer()
    {
        // Arrange
        var iaServiceMock = new Mock<IIaService>();
        iaServiceMock
            .Setup(s => s.AskAsync("¿Qué juegos indie recomiendas?", It.IsAny<CancellationToken>()))
            .ReturnsAsync("Te recomiendo Hades, es excelente.");

        var handler = new AskIaQuestionCommandHandler(iaServiceMock.Object);
        var command = new AskIaQuestionCommand("¿Qué juegos indie recomiendas?");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().Be("Te recomiendo Hades, es excelente.");
    }

    [Fact]
    public async Task Handle_WhenIaServiceReturnsError_ShouldPropagateError()
    {
        // Arrange
        var iaServiceMock = new Mock<IIaService>();
        iaServiceMock
            .Setup(s => s.AskAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Error.Failure(description: "Error al procesar la pregunta con la IA."));

        var handler = new AskIaQuestionCommandHandler(iaServiceMock.Object);
        var command = new AskIaQuestionCommand("¿Qué juegos indie recomiendas?");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.Failure);
    }
}