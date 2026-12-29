using AutoMapper;
using MediatR;
using UrlShortener.Application.Contracts.Persistence;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;

namespace UrlShortener.Application.Features.Link.Queries.GetLink;

public class GetLinkQueryHandler : IRequestHandler<GetLinkQuery , GetLinkDto?>
{
    private readonly ILinkRepository _linkRepository;
    private readonly IClickEventRepository _clickEventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetLinkQueryHandler(ILinkRepository linkRepository
        , IClickEventRepository clickEventRepository
        , IUnitOfWork unitOfWork
        , IMapper mapper)
    {
        _linkRepository = linkRepository;
        _clickEventRepository = clickEventRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    
    public async Task<GetLinkDto?> Handle(GetLinkQuery request, CancellationToken cancellationToken)
    {
        var link = await _linkRepository.GetByShortCode(request.ShortCode);
       

        if (link is null)
        {
            return null;
        }
        if (link.ExpiresAt < DateTime.UtcNow)
        {
            throw new BusinessRuleException("Link is  expired");
        }

        try
        {
            var clickEvent = new ClickEvent(link.Id);
            await _clickEventRepository.Add(clickEvent);
            await _unitOfWork.Commit();
        }
        catch (Exception e)
        {
            _unitOfWork.Rollback();
        }
        
        
        return _mapper.Map<GetLinkDto>(link);
    }
}