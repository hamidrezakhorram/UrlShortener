using AutoMapper;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using UrlShortener.Application.Contracts.Persistence;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Application.Features.Link.Queries.GetLink;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;

namespace UrlShortener.UnitTests.Application.Features.Link;

public class GetLinkQueryHandlerTests
{
    private readonly ILinkRepository _linkRepository;
    private readonly IClickEventRepository _clickEventRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly GetLinkQueryHandler _handler;
    private readonly FakeTimeProvider _timeProvider = new();

    public GetLinkQueryHandlerTests()
    {
        _linkRepository = NSubstitute.Substitute.For<ILinkRepository>();
        _clickEventRepository = NSubstitute.Substitute.For<IClickEventRepository>();
        _unitOfWork = NSubstitute.Substitute.For<IUnitOfWork>();
        _mapper = NSubstitute.Substitute.For<IMapper>();
        _handler = new GetLinkQueryHandler(_linkRepository, _clickEventRepository, _unitOfWork, _mapper, _timeProvider);
    }

    [Fact]
    public async void Handler_ShortCodeDoesNotExist_ReturnsNull()
    {
        const string shortCode = "abcdefgh";
        var query = new GetLinkQuery { ShortCode = shortCode };
        _linkRepository.GetByShortCode(shortCode).Returns((UrlShortener.Domain.Entities.Link?)null);
        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Null(result);
        await _clickEventRepository.Received(0).Add(Arg.Any<ClickEvent>());
        await _unitOfWork.Received(0).Commit();
    }

    [Fact]
    public async void Handler_ShortCodeExpired_ThrowsBusinessRuleException()
    {
        const string shortCode = "abcdefgh";
        var query = new GetLinkQuery { ShortCode = shortCode };
        
        _timeProvider.SetUtcNow(DateTimeOffset.UtcNow);

        
        var link = new UrlShortener.Domain.Entities.Link(Guid.CreateVersion7(), shortCode
            , "https://www.google.com", DateTime.UtcNow.AddDays(1));
        
        _timeProvider.Advance(TimeSpan.FromDays(2));

        _linkRepository.GetByShortCode(shortCode).Returns(link);
        await Assert.ThrowsAsync<BusinessRuleException>(async () =>
            await _handler.Handle(query, CancellationToken.None));
        await _clickEventRepository.Received(0).Add(Arg.Any<ClickEvent>());
        await _unitOfWork.Received(0).Commit();
    }

    [Fact]
    public async void Handler_ShortCodeExists_ReturnGetLinkDto()
    {
        const string shortCode = "abcdefgh";
        const string orginalUrl = "https://www.google.com";
        var query = new GetLinkQuery { ShortCode = shortCode };

        var link = new UrlShortener.Domain.Entities.Link(Guid.CreateVersion7(), shortCode
            , orginalUrl, DateTime.UtcNow.AddDays(1));
        var getLinkDto = new GetLinkDto
        {
            OriginalUrl = orginalUrl
        };

        var clickEvent = new ClickEvent(link.Id);
        _linkRepository.GetByShortCode(shortCode).Returns(link);
        _mapper.Map<GetLinkDto>(link).Returns(getLinkDto);

        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Same(getLinkDto, result);
        
        await _clickEventRepository.Received(1).Add(Arg.Any<ClickEvent>());
        await _unitOfWork.Received(1).Commit();
    }
}