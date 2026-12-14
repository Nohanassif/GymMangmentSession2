using System.Text.Json;
using System.Text.Json.Serialization;
using GymMangment.Contexts;
using GymMangment.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedFilePath, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedFilePath);
                    if (plans.Count > 0)
                    {
                        foreach (var plan in plans)
                        {
                            plan.Name = plan.Name.Trim();
                            plan.Description = plan.Description.Trim();
                            plan.CreatedAt = DateTime.UtcNow;
                        }

                        await dbContext.Plans.AddRangeAsync(plans, ct);
                        await dbContext.SaveChangesAsync(ct);
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed data file not found: {filePath}", filePath);

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? new List<T>();
        }
    }
}
