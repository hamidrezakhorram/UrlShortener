namespace UrlShortener.Api.Dtos.Link;

public class CreateShortLinkRequestDto
{
    public required string OriginalUrl {get; set;}
    public required DateTime? ExpiresAt {get; set;}
}