using GymMangment.Entities.Enums;

namespace GymMangment.Entities
{
    public class Trainer : GymUser
    {
        // Note: HireDate is mapped to CreatedAt column via Fluent API
        public Specialties Specialties { get; set; }

        // Navigation Property: A Trainer conducts many Sessions
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
