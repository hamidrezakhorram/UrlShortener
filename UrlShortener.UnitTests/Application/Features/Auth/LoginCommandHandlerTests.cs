using NSubstitute;
using UrlShortener.Application.Features.Auth.Commands.Login;
using UrlShortener.Application.Security;
using UrlShortener.Application.Utilities;

namespace UrlShortener.UnitTests.Application.Features.Auth;

public class LoginCommandHandlerTests
{
    private readonly IIdentityService _identity;
    private readonly IJwtTokenService _jwtToken;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _identity = NSubstitute.Substitute.For<IIdentityService>();
        _jwtToken = NSubstitute.Substitute.For<IJwtTokenService>();
        _handler = new LoginCommandHandler(
            _jwtToken, _identity);
    }

    [Fact]
    public async void Handler_ValidLogin_ReturnsTokenDto()
    {
        const string email = "test@gmil.com";
        const string password = "password";

        var userId = Guid.CreateVersion7();
        
        var tokens = new TokenDto{
            AccessToken = "access-token",
            RefreshToken = "new-refresh-token",
            RefreshExpiresUtc = DateTime.UtcNow};

        var command = new LoginCommand
        {
            Email = email,
            Password = password,
        };
        
        
        
        _identity.ValidateCredentials(email, password).Returns(userId);
        _jwtToken.Start(userId).Returns(tokens);
        var response = await _handler.Handle(command, CancellationToken.None);
        Assert.Same(tokens, response);
        
        await _identity.Received().ValidateCredentials(email, password);
        await _jwtToken.Received().Start(userId);

    }

    [Fact]
    public async void Handler_InvalidLogin_ReturnsNull()
    {
        const string email = "test@gmil.com";
        const string password = "password";

        var userId = Guid.CreateVersion7();
        
        var tokens = new TokenDto
        {
            AccessToken = "access-token",
            RefreshToken = "new-refresh-token",
            RefreshExpiresUtc = DateTime.UtcNow
            
        };

        var command = new LoginCommand
        {
            Email = email,
            Password = password,
        };
        
        
        
        _identity.ValidateCredentials(email,"").Returns((Guid?) null);
        var response = await _handler.Handle(command, CancellationToken.None);
        Assert.Null(response);
        
        await _identity.Received().ValidateCredentials(email, password);
        await _jwtToken.Received(0).Start(userId);
    }
}