using Microsoft.Extensions.DependencyInjection;
using UrlShortener.Application.Notifications;
using UrlShortener.Infrastructure.Notification;

namespace UrlShortener.Infrastructure;

public static class RegisterInfrastructureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<INotificationService, EmailService>();
        return services;
    }
}