using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Persistence.Repositories;

public class LinkRepository : Repository<Link> , ILinkRepository
{
    public LinkRepository(UrlShortenerDbContext db) : base(db)
    {
        
    }
}