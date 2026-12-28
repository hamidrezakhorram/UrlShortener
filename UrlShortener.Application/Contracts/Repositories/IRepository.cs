namespace UrlShortener.Application.Contracts.Repositories;

public interface IRepository<T> where T :  class
{
    Task<T> Get(Guid id);
    Task<IEnumerable<T>> GetAll();
    Task<T> Add(T item);
    Task Update(T item);
    Task Delete(T item);
}