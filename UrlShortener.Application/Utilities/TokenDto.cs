namespace UrlShortener.Application.Utilities;

public class TokenDto
{
    public string AccessToken { get; set; } 
    public string RefreshToken { get; set; }
    public DateTime RefreshExpiresUtc { get; set; }
}