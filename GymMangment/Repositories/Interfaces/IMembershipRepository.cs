using GymMangment.Entities;
using System.Linq.Expressions;

namespace GymMangment.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
        Task<IEnumerable<Membership>> GetAllWithMemberAndPlanAsync(CancellationToken ct = default);
    }
}
