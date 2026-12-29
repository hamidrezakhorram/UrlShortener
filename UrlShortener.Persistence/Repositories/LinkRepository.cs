using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;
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

    public async Task<IEnumerable<LinkClickStaticDto>> GetUserLinkClickStatics(Guid userId)
    {
        var result = await _db.Links
            .Where(l => l.UserId == userId)
            .Select(l => new LinkClickStaticDto
            {
                LinkId = l.Id,
                ShortCode =  l.ShortCode,
                OriginalUrl = l.OriginalUrl,
                
                CurrentDayClickCount = _db.ClickEvents.Count(ce =>
                    ce.LinkId == l.Id &&
                    ce.OccurredAt >= DateTime.UtcNow.Date),

                CurrentWeekClickCount = _db.ClickEvents.Count(ce =>
                    ce.LinkId == l.Id &&
                    ce.OccurredAt >= DateTime.UtcNow.AddDays(-7)),

                CurrentMonthClickCount = _db.ClickEvents.Count(ce =>
                    ce.LinkId == l.Id &&
                    ce.OccurredAt >= DateTime.UtcNow.AddMonths(-1)),

                CurrentYearClickCount = _db.ClickEvents.Count(ce =>
                    ce.LinkId == l.Id &&
                    ce.OccurredAt >= DateTime.UtcNow.AddYears(-1)),

                TotalClickCount = _db.ClickEvents.Count(ce =>
                    ce.LinkId == l.Id)
            })
            .ToListAsync();
        return result;
    }
}