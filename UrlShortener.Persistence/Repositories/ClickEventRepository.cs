using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Persistence.Repositories;

public class ClickEventRepository : Repository<ClickEvent> , IClickEventRepository
{
    public ClickEventRepository(UrlShortenerDbContext db) : base(db)
    {
        
    }
}