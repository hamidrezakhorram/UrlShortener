using MediatR;
using UrlShortener.Application.Utilities;

namespace UrlShortener.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<TokenDto?>
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}