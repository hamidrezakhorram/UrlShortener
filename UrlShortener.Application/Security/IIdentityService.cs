using UrlShortener.Application.Features.Auth.Queries.GetUserInfo;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Enums;

namespace UrlShortener.Application.Security;

public interface IIdentityService
{
    public Task<Guid> Register(string email, string password);

    public Task<Guid?> ValidateCredentials(
        string email, string password);

    public Task<string> GenerateVerificationCode(Guid userId);

    public Task<bool> VerifyEmail(string email, string code);

    public Task<UserRole> GetRole(User user);

    public Task<(Guid Id, string Email)?> UnconfirmedId(string email);
    public Task<UserInfoDto?> FindUser(Guid id);
}