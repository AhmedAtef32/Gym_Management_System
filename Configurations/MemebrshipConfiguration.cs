using GYM_Project.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Project.Configurations
{
    public class MemebrshipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.Ignore(x => x.Status);

            builder.HasOne(x => x.Member)
                .WithMany(x => x.MemberSubscriptions)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Plan)
               .WithMany(x => x.PlanSubscriptions)
               .HasForeignKey(x => x.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
            ;
        }
    }
}
