using NSubstitute;
using NSubstitute.ExceptionExtensions;
using UrlShortener.Application.Contracts.Persistence;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Application.Exceptions;
using UrlShortener.Application.Features.Link.Commands.CreateShortLink;

namespace UrlShortener.UnitTests.Application.Features.Link;

public class CreateShortLinkCommandHandlerTests
{
    private readonly ILinkRepository _linkRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateShortLinkCommandHandler _handler;
    
    private static Guid userId = Guid.CreateVersion7();
    private static string originalUrl = "https://www.google.com/";
    private static DateTime expiresAt = DateTime.UtcNow.AddHours(1);

    public CreateShortLinkCommandHandlerTests()
    {
        _linkRepository = NSubstitute.Substitute.For<ILinkRepository>();
        _unitOfWork = NSubstitute.Substitute.For<IUnitOfWork>();
        _handler = new CreateShortLinkCommandHandler(_linkRepository, _unitOfWork);
    }

    [Fact]
    public async void Handler_CreateShortLink_ReturnShortLink()
    {

        var command = new CreateShortLinkCommand
        {
            OriginalUrl = originalUrl,
            UserId = userId,
            ExpiresAt = expiresAt
        };
        _linkRepository.Add(Arg.Any<UrlShortener.Domain.Entities.Link>())
            .Returns(call => call.Arg<UrlShortener.Domain.Entities.Link>());
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.Equal(7, result.Length);
        
       await _unitOfWork.Received().Commit();
        
    }

    [Fact]
    public async void Handler_CreateShortLink_ThrowShortCodeGenerationException()
    {
        _unitOfWork.Commit().Throws<UniqueConstraintViolationException>();
        var command = new CreateShortLinkCommand
        {
            OriginalUrl = originalUrl,
            UserId = userId,
            ExpiresAt = expiresAt
        };
        
       await Assert.ThrowsAsync<ShortCodeGenerationException>(async () =>await _handler.Handle(command, CancellationToken.None));

       await _unitOfWork.Received(5).Commit();

       await _unitOfWork.Received(1).Rollback();


    }
}