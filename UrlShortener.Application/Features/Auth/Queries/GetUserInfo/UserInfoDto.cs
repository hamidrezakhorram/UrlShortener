namespace UrlShortener.Application.Features.Auth.Queries.GetUserInfo;

public class UserInfoDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? SubscriptionExpiresAt { get; set; }
    public string Role { get; set; } ="";
}