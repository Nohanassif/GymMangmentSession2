using GymMangment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangment.Configurations
{
    public class SessionConfiguration: IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

            // Capacity (1 to 25) & EndDate > StartDate Check Constraints
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("CK_SessionCapacity", "[Capacity] BETWEEN 1 AND 25");
                T.HasCheckConstraint("CK_SessionEndDateAfterStart", "[EndDate] > [StartDate]");
            });

            // Relationship: 1 Trainer -> Many Sessions
            builder.HasOne(s => s.Trainer)
                   .WithMany(t => t.Sessions)
                   .HasForeignKey(s => s.TrainerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
