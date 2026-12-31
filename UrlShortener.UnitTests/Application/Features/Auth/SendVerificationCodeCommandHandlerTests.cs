using System.Security.Principal;
using NSubstitute;
using UrlShortener.Application.Features.Auth.Commands.SendVerificationCode;
using UrlShortener.Application.Notifications;
using UrlShortener.Application.Security;
using UrlShortener.Domain.Entities;

namespace UrlShortener.UnitTests.Application.Features.Auth;

public class SendVerificationCodeCommandHandlerTests
{
    private readonly SendVerificationCodeCommandHandler _handler;
    private readonly IIdentityService _identity;
    private readonly INotificationService _notification;

    public SendVerificationCodeCommandHandlerTests()
    {
        _identity = NSubstitute.Substitute.For<IIdentityService>();
        _notification = NSubstitute.Substitute.For<INotificationService>();
        _handler = new SendVerificationCodeCommandHandler(_identity, _notification);
    }


    [Fact]
    public async void Handler_ValidRequest_ReturnsTrue()
    {
        const string email = "test@gmail.com";
        const string code = "123456";
        var userId = Guid.CreateVersion7();

        var command = new SendVerificationCodeCommand
        {
            Email = email
        };

        
        _identity.UnconfirmedId(email).Returns((userId , email));
        _identity.GenerateVerificationCode(userId).Returns(code);
        
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.True(result);
        await _identity.Received(1).GenerateVerificationCode(userId);
        await _notification.Received(1).SendVerificationCode(email, code);

    }

    [Fact]
    public async void Handler_UserNotUnconfirmed_ReturnsFalse()
    {
        const string email = "test@gmail.com";
        const string code = "123456";
        var userId = Guid.CreateVersion7();

        var command = new SendVerificationCodeCommand
        {
            Email = email
        };

        
        _identity.UnconfirmedId(email)
            .Returns(((Guid Id, string Email)?)null);
        
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.False(result);
        await _identity.Received(0).GenerateVerificationCode(userId);
        await _notification.Received(0).SendVerificationCode(email, code);
    }
}