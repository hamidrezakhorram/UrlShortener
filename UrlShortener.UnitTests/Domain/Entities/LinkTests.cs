using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;

namespace UrlShortener.UnitTests.Domain.Entities;

public class LinkTests
{
    
    
    
    [Fact]
    public void Constructor_CreateLink_ThrowBusinessException()
    {
        var userId = Guid.CreateVersion7();
        string shortCode = "1234567";
        string OriginalUrl = "https://www.google.com/";
        DateTime expiresAt = DateTime.UtcNow.AddHours(-1);
        Assert.Throws<BusinessRuleException>(() => new Link(userId, shortCode, OriginalUrl, expiresAt));
    }

    [Fact]
    public void Constructor_CreateLink_Successfully()
    {
        var userId = Guid.CreateVersion7();
        string shortCode = "1234567";
        string OriginalUrl = "https://www.google.com/";
        DateTime expiresAt = DateTime.UtcNow.AddHours(1);
        var link = new Link(userId, shortCode, OriginalUrl, expiresAt);
        
    }
}