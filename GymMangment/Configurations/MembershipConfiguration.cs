using GymMangment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangment.Configurations
{
    public class MembershipConfiguration: IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            // Map CreatedAt property to StartDate column with default SQL insertion date
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasKey(X => X.Id);
           
            // Ignore computed Status property
            builder.Ignore(ms => ms.Status);

            // Relationships
            builder.HasOne(ms => ms.Member)
                   .WithMany(m => m.Memberships)
                   .HasForeignKey(ms => ms.MemberId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ms => ms.Plan)
                   .WithMany(p => p.Memberships)
                   .HasForeignKey(ms => ms.PlanId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
