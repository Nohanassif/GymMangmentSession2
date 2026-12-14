using GymMangment.Entities;
using GymMangment.Repositories.Classes;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Memberships;

namespace GymMangment.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Membership> _membershipGenericRepository;
        public MembershipService(
            IMembershipRepository membershipRepository,
            IGenericRepository<Plan> planRepository,
            IGenericRepository<Member> memberRepository,
            IGenericRepository<Membership> membershipGenericRepository)
        {
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
            _membershipGenericRepository = membershipGenericRepository;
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

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var result = new List<PlanSelectListViewModel>();

            foreach (var plan in plans)
            {
                if (plan.IsActive)
                {
                    result.Add(new PlanSelectListViewModel
                    {
                        Id = plan.Id,
                        Name = plan.Name
                    });
                }
            }

            return result;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var result = new List<MemberSelectListViewModel>();

            foreach (var member in members)
            {
                result.Add(new MemberSelectListViewModel
                {
                    Id = member.Id,
                    Name = member.Name
                });
            }

            return result;
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (model is null)
                return false;

            var member = await _memberRepository.GetByIdAsync(model.MemberId, ct);
            if (member is null)
                return false;

            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var now = DateTime.Now;
            var hasActiveOrUpcoming = await _membershipRepository.AnyAsync(
                m => m.MemberId == model.MemberId && m.EndDate >= now,
                ct);

            if (hasActiveOrUpcoming)
                return false;
            var startDate = model.StartDate ?? now;
            if (startDate.Date < now.Date)
                return false;

            var endDate = startDate.AddDays(plan.DurationDays);

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = endDate
            };
            var affectedRows = await _membershipGenericRepository.AddAsync(membership, ct);
            return affectedRows > 0;

        }

        // Cancel an upcoming membership by deleting it, or end an active membership now
        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // Find the target non-expired membership by id
            var membership = await _membershipGenericRepository.FirstOrDefaultAsync(m => m.Id == id && m.EndDate > now);
            if (membership is null)
                return false;

            int affected;

            if (membership.StartDate > now) // Upcoming membership: remove record
            {
                affected = await _membershipGenericRepository.DeleteAsync(membership, ct);
            }
            else // Active membership: set EndDate to now and update
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;

                affected = await _membershipGenericRepository.UpdateAsync(ct);
            }

            return affected > 0;
        }
        

    }
}

