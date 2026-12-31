using NSubstitute;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;

namespace UrlShortener.UnitTests.Application.Features.Link;

public class GetLinkStaticsQueryHandlerTests
{
    private readonly ILinkRepository _linkRepository;
    private readonly GetLinkStaticsQueryHandler _handler;

    public GetLinkStaticsQueryHandlerTests()
    {
        _linkRepository = NSubstitute.Substitute.For<ILinkRepository>();
        _handler = new GetLinkStaticsQueryHandler(_linkRepository);
    }

    [Fact]
    public async void Handler_StaticsExist_ReturnLinkClickStaticDtoList()
    {
        var userId = Guid.CreateVersion7();
        
        var query = new GetLinkStaticsQuery
        {
            UserId = userId
        };
        var linkClickStaticDto = new LinkClickStaticDto
        {
          LinkId   =  Guid.CreateVersion7(),
          ShortCode = "abcdefgh",
          OriginalUrl =  "https://www.google.com",
          CurrentDayClickCount = 0,
          CurrentMonthClickCount = 0,
          CurrentYearClickCount = 0,
          CurrentWeekClickCount = 0,
          TotalClickCount = 0
        };

        var list = new List<LinkClickStaticDto>
        {
            linkClickStaticDto
        };

        _linkRepository.GetUserLinkClickStatics(userId).Returns(list);
        
        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Same(list, result);
    }

    [Fact]
    public async void Handler_StaticsNotFound_ReturnEmptyList()
    {
        var userId = Guid.CreateVersion7();
        
        var query = new GetLinkStaticsQuery
        {
            UserId = userId
        };
        
        _linkRepository.GetUserLinkClickStatics(userId).Returns(Array.Empty<LinkClickStaticDto>());
        
        var result = await _handler.Handle(query, CancellationToken.None);
        
        Assert.NotNull(result);
        Assert.Empty(result);

        await _linkRepository.Received(1).GetUserLinkClickStatics(userId);
    }
}