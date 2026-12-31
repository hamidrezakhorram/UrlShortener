using AutoMapper;
using NSubstitute;
using UrlShortener.Application.Features.Auth.Queries.GetUserInfo;
using UrlShortener.Application.Security;
using UrlShortener.Domain.Enums;

namespace UrlShortener.UnitTests.Application.Features.Auth;

public class GetUserInfoQueryHandlerTests
{
    private readonly IIdentityService _identity;
    private readonly GetUserInfoQueryHandler _handler;

    public GetUserInfoQueryHandlerTests()
    {
        _identity = NSubstitute.Substitute.For<IIdentityService>();
        _handler = new GetUserInfoQueryHandler(_identity);
    }

    [Fact]
    public async void Handler_GetUserInfoQuery_ReturnsUserInfoDto()
    {
        var userId = Guid.CreateVersion7();
        var query = new GetUserInfoQuery
        {
            UserId = userId
        };

        var userInfoDto = new UserInfoDto
        {
            Email = "test@gmail.com",
            Id = userId,
            CreatedAt = DateTime.UtcNow,
            Role = UserRole.User.ToString()
        };
        _identity.FindUser(userId).Returns(userInfoDto);
        
        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Same(userInfoDto, result);
    }

    [Fact]
    public async void Handler_NotGetUserInfoQuery_ReturnsNull()
    {
        var userId = Guid.CreateVersion7();
        var query = new GetUserInfoQuery
        {
            UserId = userId
        };
        
        _identity.FindUser(userId).Returns((UserInfoDto?)null);
        
        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Null(result);
    }
}