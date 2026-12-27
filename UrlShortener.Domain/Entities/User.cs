using Microsoft.AspNetCore.Identity;

namespace UrlShortener.Domain.Entities;

public class User  : IdentityUser<Guid>
{
    public DateTime CreatedAt { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }
}