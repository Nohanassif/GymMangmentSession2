using GymMangment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangment.Configurations
{
    public class MemberConfiguration : GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public override void Configure(EntityTypeBuilder<Member> builder)
        {
            // Map CreatedAt property to JoinDate column with default SQL insertion date
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()")
                            .HasColumnName("JoinDate");
                  

            base.Configure(builder);
        }
    }

}
