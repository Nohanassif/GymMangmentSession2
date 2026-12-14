using GymMangment.Entities.Enums;

namespace GymMangment.ViewModels.Trainers
{
    public class TrainerViewModel
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public Specialties Specialties { get; set; }
        public DateTime HireDate { get; set; }
    }
}
