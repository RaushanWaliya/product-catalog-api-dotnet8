using Microsoft.EntityFrameworkCore;
using ProductCatalog.Infrastructure.Data;

namespace ProductCatalog.Api.Extensions;

public static class DatabaseInitializationExtensions
{
    public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider services, IWebHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitialization");

        for (var attempt = 1; attempt <= 10; attempt++)
        {
            try
            {
                await dbContext.Database.EnsureCreatedAsync();
                logger.LogInformation("Database is ready.");
                return;
            }
            catch (Exception exception) when (attempt < 10)
            {
                logger.LogWarning(exception, "Database is not ready yet. Retrying attempt {Attempt}/10.", attempt);
                await Task.Delay(TimeSpan.FromSeconds(5));
            }
        }

        await dbContext.Database.EnsureCreatedAsync();
    }
}
