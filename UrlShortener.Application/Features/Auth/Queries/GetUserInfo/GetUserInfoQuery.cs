using MediatR;

namespace UrlShortener.Application.Features.Auth.Queries.GetUserInfo;

public class GetUserInfoQuery : IRequest<UserInfoDto?>
{
    public required Guid UserId { get; set; }
}