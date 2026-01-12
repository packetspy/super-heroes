using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SuperHero.Infra.Data;

public static class DatabaseInitializer
{
    public static void Initialize(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var databaseMode = configuration.GetSection("DatabaseMode").Value;
        if (databaseMode == "inMemory")
            context.Database.EnsureCreated();
        else
            context.Database.Migrate();
    }
}