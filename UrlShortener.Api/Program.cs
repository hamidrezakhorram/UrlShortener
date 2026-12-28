using DotNetEnv;
using Microsoft.OpenApi;
using UrlShortener.Application;
using UrlShortener.Infrastructure;
using UrlShortener.Persistence;
using UrlShortener.Security;

Env.NoClobber().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration["EMAIL_CONFIGURATIONS:EMAIL"] =
    Environment.GetEnvironmentVariable("EMAIL");

builder.Configuration["EMAIL_CONFIGURATIONS:PASSWORD"] =
    Environment.GetEnvironmentVariable("PASSWORD");

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "URL Shortener API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});


builder.Services
    .AddSecurityServices(builder.Configuration)
    .AddIdentityStores();builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();
builder.Services.AddPersistenceServices(builder.Configuration);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();