using GYM_Project.Entites;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Contexts
{
    public class GymDbContext : DbContext
    {

        public GymDbContext(DbContextOptions options):base(options)
        {
            
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
        }
        public DbSet<Member> members { get; set; }
        public DbSet<Trainer> trainers { get; set; }
        public DbSet<Plan> plans { get; set; }
        public DbSet<Session> sessions { get; set; }
        public DbSet<Membership> memberships { get; set; }
    }
}
