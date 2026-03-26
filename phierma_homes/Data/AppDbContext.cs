using Microsoft.EntityFrameworkCore;
using phierma_homes.Models;

namespace phierma_homes.Data
{
    public class AppDbContext : DbContext
    {
        // Correct constructor
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Properties> Property { get; set; }
        public DbSet<UserProfile> UserProfile { get; set; }
        public DbSet<Files> Files { get; set; }
        public DbSet<BackgroundImage> BackgroundImages { get; set; }

    }
}
