using MediatR;

namespace UrlShortener.Application.Features.Auth.Commands.SendVerificationCode;

public class SendVerificationCodeCommand : IRequest<bool>
{
    public required string Email { get; set; }
}