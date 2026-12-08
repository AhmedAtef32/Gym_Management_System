using GYM_Project.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Project.Configurations
{
    public class GymuUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                          .HasColumnType("Varchar")
                          .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("Varchar")
                .HasMaxLength(100)
                .IsUnicode();

            builder.Property(x => x.Phone)
              .HasColumnType("Varchar")
              .HasMaxLength(11)
              .IsUnicode();

            builder.Property(x => x.Gender)
              .HasMaxLength(30)
              .HasConversion<string>();

            builder.ComplexProperty(x => x.Address);


            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Email", "[Email] like '_%@_%._%'");
                t.HasCheckConstraint("CK_Phone", "[Phone] LIKE '01[0125]________' AND [Phone] NOT LIKE '%[^0-9]%'");
            });
        }
    }
}
