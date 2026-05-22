using Microsoft.EntityFrameworkCore;
using WebApplication3.Configurations;
using WebApplication3.Models;

namespace WebApplication3.DbContexts
{
    public class GymDbContext: DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer($"Server=.;Database=Gym;Trusted_Connection=true;TrustServerCertificate=true");
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfiguration<Plan>(new PlanConfiguration());
        }
        public DbSet<Plan> Plans { get; set; }
    }
}
