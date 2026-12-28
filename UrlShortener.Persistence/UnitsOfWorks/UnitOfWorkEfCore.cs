using UrlShortener.Application.Contracts.Persistence;

namespace UrlShortener.Persistence.UnitsOfWorks;

public class UnitOfWorkEfCore : IUnitOfWork
{
    private readonly UrlShortenerDbContext _db;

    public UnitOfWorkEfCore(UrlShortenerDbContext db)
    {
        _db = db;
    }
    
    public async Task Commit()
    {
        await _db.SaveChangesAsync();
    }

    public Task Rollback()
    {
        return Task.CompletedTask;
    }
}