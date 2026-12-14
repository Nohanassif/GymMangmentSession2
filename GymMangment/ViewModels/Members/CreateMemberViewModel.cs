using GymMangment.Entities.Enums;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
namespace GymMangment.ViewModels.Members
{
    public class CreateMemberViewModel
    {

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Please select a gender.")]
        [Display(Name = "Gender")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000.")]
        [Display(Name = "Building number")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can contain letters, numbers and spaces only.")]
        [Display(Name = "Street")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "City can contain letters, numbers and spaces only.")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        // Uploaded profile image file from the form
        [Required(ErrorMessage = "Profile photo is required")]
        [Display(Name = "Profile photo")]
        public IFormFile PhotoFile { get; set; } = default!;


    }
}
