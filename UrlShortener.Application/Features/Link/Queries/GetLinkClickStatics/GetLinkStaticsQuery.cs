using MediatR;

namespace UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;

public class GetLinkStaticsQuery : IRequest<IEnumerable<LinkClickStaticDto>>
{
    public required Guid UserId { get; set; }
}