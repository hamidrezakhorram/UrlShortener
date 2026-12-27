using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Enums;

namespace UrlShortener.Security;

public class UrlShortenerSecurityDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public UrlShortenerSecurityDbContext(DbContextOptions<UrlShortenerSecurityDbContext> options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(UrlShortenerSecurityDbContext).Assembly);
        
        builder.Entity<IdentityRole<Guid>>().HasData(
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = UserRole.Admin.ToString(),
                NormalizedName = UserRole.Admin.ToString().ToUpperInvariant(),
                ConcurrencyStamp = "role-admin"
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = UserRole.User.ToString(),
                NormalizedName = UserRole.User.ToString().ToUpperInvariant(),
                ConcurrencyStamp = "role-user"
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = UserRole.PlusUser.ToString(),
                NormalizedName = UserRole.PlusUser.ToString().ToUpperInvariant(),
                ConcurrencyStamp = "role-plus-user"
            }
        );
    }
   
}