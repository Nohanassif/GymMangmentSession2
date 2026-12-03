using GymMangment.Contexts;
using GymMangment.Entities;
using GymMangment.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            // Check condition in database without tracking entities
            return await _dbContext.Memberships
                .AsNoTracking()
                .AnyAsync(predicate, ct);
        }
    }
}
