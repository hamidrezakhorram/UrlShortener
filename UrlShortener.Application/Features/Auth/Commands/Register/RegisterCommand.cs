using MediatR;

namespace UrlShortener.Application.Features.Auth.Commands.Register;

public record RegisterCommand : IRequest<bool>
{
    public required string Email { get; init; }
    public required string Password { get; init; }
}