using MediatR;

namespace UrlShortener.Application.Features.Link.Queries.GetLink;

public class GetLinkQuery : IRequest<GetLinkDto?>
{
    public required string ShortCode {get; set;}
}