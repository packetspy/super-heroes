using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SuperHero.Application.Interfaces;
using SuperHero.Application.Repositories;
using SuperHero.Application.Services;
using SuperHero.Infra.Data;
using SuperHero.Infra.Repositories;

namespace SuperHero.Api;

public static class ServiceExtension
{
    public static IServiceCollection ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseMode = configuration.GetSection("DatabaseMode").Value;
        if (databaseMode == "inMemory")
            services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("SuperHeroDbInMemory"));
        else
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }

    public static IServiceCollection RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped<IHeroRepository, HeroRepository>();
        services.AddScoped<ISuperpowerRepository, SuperpowerRepository>();
        return services;
    }

    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IHeroService, HeroService>();
        return services;
    }

    public static IServiceCollection ConfigureSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Super Hero API",
                Version = "v1",
                Description = "API for managing super heroes and their powers"
            });
        });
        return services;
    }

    public static IServiceCollection ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });

        return services;
    }
}
