namespace GymMangment.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        // Navigation Property: A Plan can be assigned to many Memberships
        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
    }
}
