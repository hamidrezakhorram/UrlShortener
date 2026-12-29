using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Contracts.Repositories;

public interface ILinkRepository : IRepository<Link>
{
    Task<Link?> GetByShortCode(string shortCode);
}