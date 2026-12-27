using MediatR;
using UrlShortener.Application.Security;

namespace UrlShortener.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, bool>
{
    private readonly IIdentityService _identity;

    public RegisterCommandHandler(IIdentityService identity)
    {
        _identity = identity;
    }
    
    public async Task<bool> Handle(RegisterCommand request, CancellationToken ct)
    {
        await _identity.Register(request.Email, request.Password);
        return true;
    }
}