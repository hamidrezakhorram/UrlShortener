using MediatR;

namespace UrlShortener.Application.Features.Auth.Commands.ConfirmVerificationCode;

public class ConfirmVerificationCodeCommand : IRequest<bool>
{
    public required string Code { get; set; }
    public required string Email { get; set; }
}