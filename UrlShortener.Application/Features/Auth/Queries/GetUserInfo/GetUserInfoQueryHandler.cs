using System.Security.Principal;
using AutoMapper;
using MediatR;
using UrlShortener.Application.Security;

namespace UrlShortener.Application.Features.Auth.Queries.GetUserInfo;

public class GetUserInfoQueryHandler : IRequestHandler<GetUserInfoQuery , UserInfoDto?>
{
    private readonly IIdentityService _identity;
    private readonly IMapper _mapper;
    
    public GetUserInfoQueryHandler(IIdentityService identity, IMapper mapper)
    {
        _identity = identity;
        _mapper = mapper;
    }
    public async Task<UserInfoDto?> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
    {
        var account = await _identity.FindUser(request.UserId);
        return account is null ? null : _mapper.Map<UserInfoDto>(account);
    }
}