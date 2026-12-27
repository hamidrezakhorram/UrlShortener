using System.Security.Principal;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Features.Auth.Queries.GetUserInfo;
using UrlShortener.Application.Security;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Enums;

namespace UrlShortener.Security.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    
    public IdentityService(
        UserManager<User> userManager,
        SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }


    public async Task<Guid> Register(string email, string password)
    {
        var userId = Guid.CreateVersion7();

        var user = new User
        {
            Id = userId,
            Email = email,
            UserName = email,
            CreatedAt = DateTime.UtcNow,
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(x => x.Description)));

        var roleResult = await _userManager.AddToRoleAsync(
            user, UserRole.User.ToString());

        if (!roleResult.Succeeded)
            throw new InvalidOperationException("Role assignment failed.");

        return user.Id;
    }

    public async Task<Guid?> ValidateCredentials(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return null;

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true);

        return result.Succeeded ? user.Id : null;
    }

    public async Task<string> GenerateVerificationCode(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
                   ?? throw new InvalidOperationException("User not found.");

        return await _userManager
            .GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task<bool> VerifyEmail(string email, string code)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || user.EmailConfirmed)
            return false;

        var result = await _userManager
            .ConfirmEmailAsync(user, code);

        return result.Succeeded;
    }

    public async Task<UserRole> GetRole(User user)
    {
        var roleList = await _userManager.GetRolesAsync(user);
        if (!Enum.TryParse<UserRole>(roleList.SingleOrDefault(), true, out var role)
            || !Enum.IsDefined(role))
            throw new InvalidOperationException("Invalid or missing user role.");
        return role;
    }
    
    public async Task<UserInfoDto?> FindUser(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null || !user.EmailConfirmed || await _userManager.IsLockedOutAsync(user))
        {
            return null;
        }
        var userRole = await GetRole(user);
        return new UserInfoDto
        {
            Id = user.Id,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            SubscriptionExpiresAt = user.SubscriptionExpiresAt,
            Role = userRole.ToString()
        };
    }
    
    public async Task<(Guid Id, string Email)?> UnconfirmedId(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user is { EmailConfirmed: false } ? (user.Id, user.Email!) : null;
    }
}