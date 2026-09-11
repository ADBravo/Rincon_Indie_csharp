using FluentAssertions;
using Moq;
using RinconIndie.Application.Common.Interfaces;
using RinconIndie.Application.Emails.Commands.NotifyUser;
using Xunit;

namespace RinconIndie.Application.Tests.Emails.Commands;

public class NotifyUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCallEmailServiceWithCorrectEmail()
    {
        // Arrange
        var emailServiceMock = new Mock<IEmailService>();
        var handler = new NotifyUserCommandHandler(emailServiceMock.Object);

        var command = new NotifyUserCommand("usuario@example.com");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeFalse();

        emailServiceMock.Verify(
            e => e.SendWelcomeEmailAsync(command.Email, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}