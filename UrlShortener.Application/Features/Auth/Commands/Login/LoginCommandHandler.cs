using MediatR;
using UrlShortener.Application.Security;
using UrlShortener.Application.Utilities;

namespace UrlShortener.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand , TokenDto?>
{
    private readonly IJwtTokenService _jwtToken;
    private readonly IIdentityService _identity;

    public LoginCommandHandler(IJwtTokenService jwtToken, IIdentityService identity)
    {
        _jwtToken = jwtToken;
        _identity = identity;
    }
    
    public async Task<TokenDto?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var id = await _identity.ValidateCredentials(request.Email, request.Password);
        return id.HasValue ? await _jwtToken.Start(id.Value) : null;
       
    }
}