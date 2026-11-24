using GymMangment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangment.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public override void Configure(EntityTypeBuilder<Trainer> builder)
        {
            // Map CreatedAt property to HireDate column with default SQL insertion date

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()")
                 .HasColumnName("HireDate");
                   

            base.Configure(builder);
        }
    }
}