using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UrlShortener.Application.Security;
using UrlShortener.Application.Utilities;
using UrlShortener.Domain.Entities;
using UrlShortener.Security.Settings;

namespace UrlShortener.Security.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwtSettings;
    private readonly UserManager<User> _userManager;
    private readonly SymmetricSecurityKey _signingKey;

    public JwtTokenService(
        IOptions<JwtSettings> jwtSettings,
        UserManager<User> userManager)
    {
        _jwtSettings = jwtSettings.Value;
        _userManager = userManager;

        _signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(_jwtSettings.Key));
    }

    public async Task<TokenDto?> Start(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user is null ||
            !user.EmailConfirmed ||
            await _userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        var refreshExpiresUtc = DateTime.UtcNow
            .AddDays(_jwtSettings.RefreshExpirationDays);

        return await GenerateTokens(user, refreshExpiresUtc);
    }

    public async Task<TokenDto?> Rotate(string token)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 8192)
            return null;

        var handler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = _jwtSettings.Issuer,
            ValidAudience = _jwtSettings.RefreshAudience,

            IssuerSigningKey = _signingKey,

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            RequireExpirationTime = true,
            RequireSignedTokens = true,

            ClockSkew = TimeSpan.Zero
        };

        ClaimsPrincipal principal;
        SecurityToken validatedToken;

        try
        {
            principal = handler.ValidateToken(
                token,
                validationParameters,
                out validatedToken);
        }
        catch (SecurityTokenException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }

        var tokenType = principal.FindFirst("token_type")?.Value;

        if (tokenType != "refresh")
            return null;

        var userId = principal.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(userId, out var id))
            return null;

        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user is null ||
            !user.EmailConfirmed ||
            await _userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        return await GenerateTokens(user, validatedToken.ValidTo);
    }

    private async Task<TokenDto> GenerateTokens(
        User user,
        DateTime refreshExpiresUtc)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = GenerateAccessToken(user, roles);

        var refreshToken = GenerateRefreshToken(
            user,
            refreshExpiresUtc);

        return new TokenDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RefreshExpiresUtc = refreshExpiresUtc
        };
           
    }

    private string GenerateAccessToken(
        User user,
        IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

            new(JwtRegisteredClaimNames.Email, user.Email!),

            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            new("token_type", "access")
        };

        claims.AddRange(
            roles.Select(role => new Claim("role", role)));

        return GenerateJwt(
            claims,
            _jwtSettings.Audience,
            DateTime.UtcNow.AddMinutes(
                _jwtSettings.ExpirationMinutes));
    }

    private string GenerateRefreshToken(
        User user,
        DateTime expiresUtc)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            new("token_type", "refresh")
        };

        return GenerateJwt(
            claims,
            _jwtSettings.RefreshAudience,
            expiresUtc);
    }

    private string GenerateJwt(
        IEnumerable<Claim> claims,
        string audience,
        DateTime expiresUtc)
    {
        var credentials = new SigningCredentials(
            _signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresUtc,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}