using System.Security.Principal;
using AutoMapper;
using MediatR;
using UrlShortener.Application.Security;

namespace UrlShortener.Application.Features.Auth.Queries.GetUserInfo;

public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery , UserInfoDto?>
{
    private readonly IIdentityService _identity;
    
    public GetUserInfoQueryHandler(IIdentityService identity)
    {
        _identity = identity;
        
    }
    public async Task<UserInfoDto?> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
    {
        var account = await _identity.FindUser(request.UserId);
        return account is null ? null : account;
    }
}