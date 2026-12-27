using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using UrlShortener.Application.Security;
using UrlShortener.Domain.Entities;
using UrlShortener.Security.Services;
using UrlShortener.Security.Settings;

namespace UrlShortener.Security;

public static class RegisterSecurityServices
{
     public static IServiceCollection AddSecurityServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        
        services.AddDbContext<UrlShortenerSecurityDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));
        });

        // Identity
        services.AddIdentityCore<User>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.SignIn.RequireConfirmedEmail = true;

            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;

            options.Lockout.AllowedForNewUsers = true;

            options.Lockout.MaxFailedAccessAttempts = 5;

            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);

            options.Tokens.EmailConfirmationTokenProvider =
                TokenOptions.DefaultEmailProvider;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<UrlShortenerSecurityDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        // JWT Settings
        var jwtSection = configuration.GetRequiredSection(
            JwtSettings.SectionName);

        var jwtSettings = jwtSection.Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        var key = Convert.FromBase64String(jwtSettings.Key);

        if (key.Length < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 256 bits.");

        if (string.IsNullOrWhiteSpace(jwtSettings.Issuer)
            || string.IsNullOrWhiteSpace(jwtSettings.Audience)
            || jwtSettings.ExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "Invalid JWT configuration.");
        if (jwtSettings.RefreshExpirationDays <= 0)
            throw new InvalidOperationException(
                "Invalid refresh token expiration.");

        services.AddSingleton(
            Microsoft.Extensions.Options.Options.Create(jwtSettings));
        

        // Authentication
        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(key),

                        ValidAlgorithms =
                            new[] { SecurityAlgorithms.HmacSha256 },

                        NameClaimType = "email",
                        RoleClaimType = "role",

                        ClockSkew = TimeSpan.Zero
                    };
            });

       
        services.AddAuthorization();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}