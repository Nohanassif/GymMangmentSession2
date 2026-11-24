using GymMangment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangment.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            // Name: Varchar(50)
            builder.Property(X => X.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            // Email: Varchar(100), Unique, and Valid Email Format Check Constraint
            builder.Property(X => X.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.HasIndex(X => X.Email)
                   .IsUnique();

            // Phone: Varchar(11), Unique, and Egyptian Phone Format Check Constraint
            builder.Property(X => X.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.HasIndex(X => X.Phone)
                   .IsUnique();

            // Database Check Constraints for Email & Egyptian Phone
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("CK_GymUserValidEmail", "[Email] LIKE '_%@_%._%'");
                T.HasCheckConstraint("CK_GymUserPhone", "([Phone] LIKE '010%' OR [Phone] LIKE '011%' OR [Phone] LIKE '012%' OR [Phone] LIKE '015%') AND LEN([Phone]) = 11");
            });
            builder.ComplexProperty(x => x.Address); // Composite attribute
        }
    }
}
