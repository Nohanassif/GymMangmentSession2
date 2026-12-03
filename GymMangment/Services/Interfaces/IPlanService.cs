using GymMangment.Models.PlanViewModels;
using GymMangment.ViewModels;

namespace GymMangment.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<(UpdatePlanViewModel? Model, string? ErrorMessage, bool NotFound)> GetPlanForEditAsync(int id, CancellationToken ct = default);
        Task<(bool Success, string? ErrorMessage, bool NotFound)> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
    }

}
