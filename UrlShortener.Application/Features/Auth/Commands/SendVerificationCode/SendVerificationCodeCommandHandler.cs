using MediatR;
using UrlShortener.Application.Notifications;
using UrlShortener.Application.Security;

namespace UrlShortener.Application.Features.Auth.Commands.SendVerificationCode;

public class SendVerificationCodeCommandHandler : IRequestHandler<SendVerificationCodeCommand , bool>
{
    private readonly IIdentityService _identity;
    private readonly INotificationService _notification;

    public SendVerificationCodeCommandHandler(IIdentityService identity
    , INotificationService notification)
    {
        _identity = identity;
        _notification = notification;
    }
    
    public async Task<bool> Handle(SendVerificationCodeCommand request, CancellationToken cancellationToken)
    {
        var id = await _identity.UnconfirmedId(request.Email);
        if (id.HasValue)
        {
            var code = await _identity.GenerateVerificationCode(id.Value.Id);
            await _notification.SendVerificationCode(id.Value.Email, code);
            return true;
        }
        return false;
    }
}