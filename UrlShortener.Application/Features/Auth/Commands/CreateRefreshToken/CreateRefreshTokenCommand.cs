using MediatR;
using UrlShortener.Application.Utilities;

namespace UrlShortener.Application.Features.Auth.Commands.CreateRefreshToken;

public class CreateRefreshTokenCommand :IRequest<TokenDto?>
{
    public required string RefreshToken { get; set; }
}