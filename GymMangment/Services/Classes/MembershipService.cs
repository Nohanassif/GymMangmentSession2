using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.MembershipViewModels;

namespace GymMangment.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;

        public MembershipService(IMembershipRepository membershipRepository)
        {
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllWithMemberAndPlanAsync(ct);
            var now = DateTime.Now;
            var result = new List<MembershipViewModel>();

            foreach (var m in memberships)
            {
                string status;
                if (now < m.StartDate)
                    status = "Upcoming";
                else if (now > m.EndDate)
                    status = "Expired";
                else
                    status = "Active";

                var remainingDays = status == "Expired"? 0
                    : Math.Max(0, (int)Math.Ceiling((m.EndDate - now).TotalDays));

                result.Add(new MembershipViewModel
                {
                    MemberId = m.MemberId,
                    MemberName = m.Member?.Name ?? string.Empty,
                    PlanName = m.Plan?.Name ?? string.Empty,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    RemainingDays = remainingDays,
                    Status = status
                });
            }

            return result;
        }
    }
}
