using System.ComponentModel.DataAnnotations;

namespace GymMangment.Models.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        // Displayed for reference only (not editable)
        public string PlanName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(1, 100000, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
    }
}