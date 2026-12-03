using GymMangment.Models.PlanViewModels;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetPlansAsync(ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
        }

        public async Task<(UpdatePlanViewModel? Model, string? ErrorMessage, bool NotFound)> GetPlanForEditAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null)
                return (null, null, true);

            if (!plan.IsActive)
                return (null, "This plan can not be edited", false);

            var hasActiveMemberships = await _membershipRepository
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships)
                return (null, "This plan can not be edited because it has active memberships.", false);

            var model = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description ?? string.Empty,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return (model, null, false);
        }

        public async Task<(bool Success, string? ErrorMessage, bool NotFound)> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null)
                return (false, null, true);

            if (!plan.IsActive)
                return (false, "This plan can not be edited", false);

            var hasActiveMemberships = await _membershipRepository
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships)
                return (false, "This plan can not be edited because it has active memberships.", false);

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.Now;

            try
            {
                var saved = await _planRepository.SaveChangesAsync(ct) > 0;
                if (!saved)
                    return (false, "Failed to update plan", false);

                return (true, null, false);
            }
            catch (DbUpdateException)
            {
                return (false, "An error occurred while saving changes to the database.", false);
            }
        }
    }
}