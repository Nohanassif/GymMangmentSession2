namespace GymMangment.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Owned Type for structured Address (BuildingNumber, Street, City)
        [Owned]
        public class Address
        {
            public int BuildingNumber { get; set; }
            public string Street { get; set; } = null!;
            public string City { get; set; } = null!;
        }
    }
}
