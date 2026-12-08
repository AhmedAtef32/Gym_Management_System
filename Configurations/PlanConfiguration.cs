using GYM_Project.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Project.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {

            builder.Property(x => x.Name)
          .HasMaxLength(100);

            builder.Property(x => x.Desctiption)
           .HasMaxLength(250);

            builder.Property(x => x.Price)
           .HasPrecision(8,2);

            builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_DurationDayes", "[DurationDays] between 1 and 365");
            });

        }
    }
}
