using UrlShortener.Application.Utilities;
using UrlShortener.Domain.Enums;

namespace UrlShortener.Application.Security;

public interface IJwtTokenService
{
  public Task<TokenDto?> Start(Guid id);
  public Task<TokenDto?> Rotate(string token);
}