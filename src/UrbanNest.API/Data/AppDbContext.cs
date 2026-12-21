using Microsoft.EntityFrameworkCore;
using UrbanNest.API.Features.Enquiries;
using UrbanNest.API.Features.Identity;
using UrbanNest.API.Features.Listings;

namespace UrbanNest.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Property> Properties => Set<Property>();

        public DbSet<Enquiry> Enquiries => Set<Enquiry>();

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Is assembly mein jitni bhi configuration classes hain, sab apply karo
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
