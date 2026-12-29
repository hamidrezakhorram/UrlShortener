using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Persistence.Repositories;

public class LinkRepository : Repository<Link> , ILinkRepository
{
    private readonly UrlShortenerDbContext _db;
    public LinkRepository(UrlShortenerDbContext db) : base(db)
    {
        _db = db;
    }

    public async Task<Link?> GetByShortCode(string shortCode)
    {
        return await _db.Links.FirstOrDefaultAsync(l => l.ShortCode == shortCode);
    }
}