using MediatR;

namespace UrlShortener.Application.Features.Link.CreateShortLink;

public class CreateShortLinkCommand :IRequest<string>
{
    public required string OriginalUrl {get; set;}
    public required Guid UserId {get; set;}
    public required DateTime? ExpiresAt {get; set;}
}