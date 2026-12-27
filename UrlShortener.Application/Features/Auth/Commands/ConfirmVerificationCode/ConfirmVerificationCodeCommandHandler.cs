using MediatR;
using UrlShortener.Application.Security;

namespace UrlShortener.Application.Features.Auth.Commands.ConfirmVerificationCode;

public class ConfirmVerificationCodeCommandHandler :IRequestHandler<ConfirmVerificationCodeCommand , bool>
{
    private readonly IIdentityService _identity;
    public ConfirmVerificationCodeCommandHandler(IIdentityService identity)
    {
        _identity = identity;
    }
    public async Task<bool> Handle(ConfirmVerificationCodeCommand request, CancellationToken cancellationToken)
    {
        return await _identity.VerifyEmail(request.Email, request.Code);
    }
}