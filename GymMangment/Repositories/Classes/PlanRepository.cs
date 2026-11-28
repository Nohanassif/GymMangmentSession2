using GymMangment.Contexts;
using GymMangment.Entities;
using GymMangment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        // Inject GymDbContext via constructor from DI container
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default)
        {
            // Read-only list -> AsNoTracking improves performance
            return await _dbContext.Plans
                                   .AsNoTracking()
                                   .ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            // Tracked entity so modifying properties will be saved on SaveChangesAsync
            return await _dbContext.Plans
                                   .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}