using GYM_Project.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Project.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {

            builder.Property(x => x.Desctiption)
                .HasMaxLength(200);

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Capacity", "[Capacity] >= 1 AND [Capacity] < 26");
                t.HasCheckConstraint("CK_EndAndStartDate", "[StartDate] < [EndDate]");
            });
        }
    }
}
