using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Emails.Commands.SendContactEmail;
using Xunit;

namespace RinconIndie.Application.Tests.Emails.Commands;

public class SendContactEmailCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCallEmailServiceWithCorrectData()
    {
        // Arrange
        var emailServiceMock = new Mock<IEmailService>();
        var handler = new SendContactEmailCommandHandler(emailServiceMock.Object);

        var command = new SendContactEmailCommand(
            "Juan Pérez",
            "juan@example.com",
            "Consulta sobre colaboraciones",
            "Hola, estoy interesado en colaborar...");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();

        emailServiceMock.Verify(
            e => e.SendContactMessageAsync(
                command.Name,
                command.Email,
                command.Subject,
                command.Message,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}