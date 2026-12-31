using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using UrlShortener.Application.Mapping;
using UrlShortener.Application.Utilities;

namespace UrlShortener.Application;

public static class RegisterApplicationServices
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        var assembly = typeof(RegisterApplicationServices).Assembly;

        // MediatR
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        // FluentValidation
        services.AddValidatorsFromAssembly(assembly);

        // AutoMapper
        services.AddAutoMapper(cfg => { }, assembly);
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}