using MediatR;
using UrlShortener.Application.Contracts.Repositories;

namespace UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;

public class GetLinkStaticsQueryHandler: IRequestHandler< GetLinkStaticsQuery, IEnumerable<LinkClickStaticDto>>
{
    private readonly ILinkRepository _linkRepository;

    public GetLinkStaticsQueryHandler(ILinkRepository linkRepository)
    {
        _linkRepository = linkRepository;
    }
    
    public async Task<IEnumerable<LinkClickStaticDto>> Handle(GetLinkStaticsQuery request, CancellationToken cancellationToken)
    {
        var result = await _linkRepository.GetUserLinkClickStatics(request.UserId);
        return result;
    }
}