using System.Security.Cryptography;
using MediatR;
using UrlShortener.Application.Contracts.Persistence;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Application.Exceptions;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Features.Link.Commands.CreateShortLink;

public class CreateShortLinkCommandHandler : IRequestHandler<CreateShortLinkCommand , string>
{
    private readonly ILinkRepository _linkRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public CreateShortLinkCommandHandler(ILinkRepository repository ,  IUnitOfWork unitOfWork)
    {
        _linkRepository = repository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<string> Handle(CreateShortLinkCommand request, CancellationToken cancellationToken)
    {
        const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        const int length = 7;
        const int maxAttempts = 5;
        
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            string shortCode = RandomNumberGenerator.GetString(alphabet, length);
            var link = new Domain.Entities.Link(request.UserId, shortCode ,request.OriginalUrl , request.ExpiresAt);
            
            try
            {
                var result= await _linkRepository.Add(link);
                await _unitOfWork.Commit();
                return result.ShortCode;
            }
            catch (UniqueConstraintViolationException)
            {
               
            }
        }
        
        await _unitOfWork.Rollback();
        throw new ShortCodeGenerationException("Could not generate a unique short code");
        
        
    }
}