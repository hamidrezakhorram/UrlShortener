using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Contracts.Repositories;

namespace UrlShortener.Persistence.Repositories;

public class Repository<T>  : IRepository<T> where T : class
{
    private readonly UrlShortenerDbContext _db;

    public Repository(UrlShortenerDbContext db)
    {
        _db = db;
    }

    public async Task<T> Get(Guid id)
    {
        return await _db.Set<T>().FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAll()
    {
        return await _db.Set<T>().ToListAsync();
    }

    public Task<T> Add(T item)
    {
        _db.Add(item);
        return Task.FromResult(item);
    }

    public Task Update(T item)
    {
        _db.Update(item);
        return Task.FromResult(item);
    }

    public Task Delete(T item)
    {
        _db.Remove(item);
        return Task.FromResult(item);
    }
}