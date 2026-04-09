using Microsoft.EntityFrameworkCore;
using ActivityTracker.Models;

namespace ActivityTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Entry> Entries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entry>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Category).HasConversion<string>();
                e.Property(x => x.Productivity).HasConversion<string?>();
                e.HasIndex(x => x.EntryDate);
                e.HasIndex(x => new { x.EntryDate, x.Category });
            });
        }
    }
}
