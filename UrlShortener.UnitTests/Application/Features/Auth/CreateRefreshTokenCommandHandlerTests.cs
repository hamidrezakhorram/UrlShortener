using NSubstitute;
using UrlShortener.Application.Features.Auth.Commands.CreateRefreshToken;
using UrlShortener.Application.Security;
using UrlShortener.Application.Utilities;

namespace UrlShortener.UnitTests.Application.Features.Auth;

public class CreateRefreshTokenCommandHandlerTests
{
    private readonly IJwtTokenService _jwtToken;
    private readonly CreateRefreshTokenCommandHandler _handler;

    public CreateRefreshTokenCommandHandlerTests()
    {
        _jwtToken = NSubstitute.Substitute.For<IJwtTokenService>();
        _handler = new CreateRefreshTokenCommandHandler(_jwtToken);
    }

    [Fact]
    public async void Handle_InvalidRefreshToken_ReturnsToken()
    {
        const string refreshToken = "refreshToken";
        
        var tokens = new TokenDto{
           AccessToken = "access-token",
          RefreshToken = "new-refresh-token",
          RefreshExpiresUtc = DateTime.UtcNow};
        
        var command = new CreateRefreshTokenCommand()
        {
            RefreshToken = refreshToken
        };
        _jwtToken.Rotate(refreshToken).Returns(tokens);
        
        var response = await _handler.Handle(command, CancellationToken.None);
        Assert.Same(response, tokens);
        
        await _jwtToken.Received().Rotate(refreshToken);
        
        
    }

    [Fact]
    public async void Handle_CreatesRefreshToken_ReturnsNull()
    {
        const string refreshToken = "refreshToken";
        
        
        var command = new CreateRefreshTokenCommand()
        {
            RefreshToken = refreshToken
        };
        _jwtToken.Rotate(refreshToken).Returns((TokenDto?)null);
        
        var response = await _handler.Handle(command, CancellationToken.None);
        Assert.Null(response);
        
        await _jwtToken.Received().Rotate(refreshToken);
    }
}