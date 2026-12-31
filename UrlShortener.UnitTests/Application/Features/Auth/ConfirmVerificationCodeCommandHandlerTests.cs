using NSubstitute;
using UrlShortener.Application.Features.Auth.Commands.ConfirmVerificationCode;
using UrlShortener.Application.Security;

namespace UrlShortener.UnitTests.Application.Features.Auth;

public class ConfirmVerificationCodeCommandHandlerTests
{
    private readonly IIdentityService _identity;
    private readonly ConfirmVerificationCodeCommandHandler _handler;

    public ConfirmVerificationCodeCommandHandlerTests()
    {
        _identity = NSubstitute.Substitute.For<IIdentityService>();
        _handler = new ConfirmVerificationCodeCommandHandler(_identity);
    }

    [Fact]
    public async void Handle_VerificationCodeIsCorrect_ReturnsTrue()
    {
        const string email = "test@gmail.com";
        const string code = "123456";

        var command = new ConfirmVerificationCodeCommand
        {
            Email = email,
            Code = code
        };
        
        _identity.VerifyEmail(email , code).Returns(true);
        var result =  await _handler.Handle(command, CancellationToken.None);
        Assert.True(result);
        
    }

    [Fact]
    public async void Handle_VerificationCodeIsNotCorrect_ReturnsFalse()
    {
        const string email = "test@gmail.com";
        const string code = "123456";

        var command = new ConfirmVerificationCodeCommand
        {
            Email = email,
            Code = code
        };
        
        _identity.VerifyEmail(email , code).Returns(false);
        var result =  await _handler.Handle(command, CancellationToken.None);
        Assert.False(result);
    }
}