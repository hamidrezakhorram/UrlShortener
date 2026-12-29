using UrlShortener.Application.Features.Link.Queries.GetLinkClickStatics;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Contracts.Repositories;

public interface ILinkRepository : IRepository<Link>
{
    Task<Link?> GetByShortCode(string shortCode);
    
    Task<IEnumerable<LinkClickStaticDto>> GetUserLinkClickStatics(Guid userId);
}