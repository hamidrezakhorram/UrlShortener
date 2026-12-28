using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Enums;

namespace UrlShortener.Persistence;

public class UrlShortenerDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UrlShortenerDbContext).Assembly);
        modelBuilder.Entity<IdentityRole<Guid>>().HasData(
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
    
    public DbSet<Link>  Links { get; set; }
    public DbSet<ClickEvent> ClickEvents { get; set; }
}