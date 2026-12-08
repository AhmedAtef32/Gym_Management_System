using GYM_Project.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Project.Configurations
{
    public class TrainerConfguration : GymuUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Speciality)
               .HasMaxLength(30)
               .HasConversion<string>();

            builder.Property(x => x.CreatedAt)
               .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("GETDATE()");

            builder.HasMany(x => x.TrainerSessions)
                .WithOne(x => x.Trainer)
                .HasForeignKey(x => x.TrainerId);
        }
    }
}
