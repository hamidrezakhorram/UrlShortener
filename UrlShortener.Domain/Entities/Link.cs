using UrlShortener.Domain.Exceptions;

namespace UrlShortener.Domain.Entities;

public class Link
{
    public Guid Id { get; private set; }
    public Guid UserId { get; set; }
    public string OriginalUrl { get; private set; }
    public string ShortCode { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public User? User { get; private set; }
    
    
    private  Link(){}

    public Link(Guid userId ,string shortCode, string originalUrl , DateTime? expiresAt)
    {
        if (expiresAt <= DateTime.UtcNow)
        {
            throw new BusinessRuleException("ExpiresAt must be in the future");
        }

        UserId = userId;
        OriginalUrl = originalUrl;
        ShortCode = shortCode;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
    }
    
}