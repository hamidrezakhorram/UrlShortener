namespace UrlShortener.Security.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = null!;

    public string Issuer { get; set; } = null!;

    public string Audience { get; set; } = null!;

    public int ExpirationMinutes { get; set; } = 15;

    public int RefreshExpirationDays { get; set; } = 7;

    public string RefreshAudience => $"{Audience}.Refresh";
}