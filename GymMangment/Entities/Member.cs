namespace GymMangment.Entities
{
    public class Member : GymUser
    {
        // Note: JoinDate is mapped to CreatedAt column via Fluent API
        public string? Photo { get; set; }
        
        // Navigation Property: A Member can have many Memberships
        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
    
    }
}
