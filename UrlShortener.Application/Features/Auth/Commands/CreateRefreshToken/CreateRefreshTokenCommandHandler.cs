using MediatR;
using UrlShortener.Application.Security;
using UrlShortener.Application.Utilities;

namespace UrlShortener.Application.Features.Auth.Commands.CreateRefreshToken;

public class CreateRefreshTokenCommandHandler : IRequestHandler<CreateRefreshTokenCommand , TokenDto?>
{
    private readonly IJwtTokenService _jwtToken;

    public CreateRefreshTokenCommandHandler(IJwtTokenService jwtToken)
    {
        _jwtToken = jwtToken;
    }
    
    public async Task<TokenDto?> Handle(CreateRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return await _jwtToken.Rotate(request.RefreshToken);
    }
}