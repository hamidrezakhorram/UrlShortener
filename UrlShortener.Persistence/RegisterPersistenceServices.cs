using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UrlShortener.Application.Contracts.Persistence;
using UrlShortener.Application.Contracts.Repositories;
using UrlShortener.Domain.Entities;
using UrlShortener.Persistence.Repositories;
using UrlShortener.Persistence.UnitsOfWorks;

namespace UrlShortener.Persistence;

public static class RegisterPersistenceServices
{
    public static IServiceCollection AddPersistenceServices( this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDbContext<UrlShortenerDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddScoped<IUnitOfWork, UnitOfWorkEfCore>();
        services.AddScoped<ILinkRepository, LinkRepository>();
        services.AddScoped<IClickEventRepository, ClickEventRepository>();
        
        
        return services;
    }
    
    public static IdentityBuilder AddIdentityStores(this IdentityBuilder builder)
    {
        return builder.AddEntityFrameworkStores<UrlShortenerDbContext>();
    }
}