using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Contracts.Persistence;
using UrlShortener.Application.Exceptions;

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
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            _db.ChangeTracker.Clear(); 
            throw new UniqueConstraintViolationException();
        }
        
    }

    public Task Rollback()
    {
        return Task.CompletedTask;
    }
}