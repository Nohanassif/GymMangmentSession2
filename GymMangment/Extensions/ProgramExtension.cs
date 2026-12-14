using GymMangment.Contexts;
using GymMangment.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app, CancellationToken ct = default)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync(ct)).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations...", pending.Count);
                await dbContext.Database.MigrateAsync(ct);
            }

            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            var seedPath = Path.Combine(webRoot, "files");

            await GymDataSeeding.SeedAsync(dbContext, seedPath, ct);
        }
    }
}
