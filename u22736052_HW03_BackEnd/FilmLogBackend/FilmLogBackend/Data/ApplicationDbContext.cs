using Microsoft.EntityFrameworkCore;
using FilmLogBackend.Models;

namespace FilmLogBackend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WatchlistItem> WatchlistItems { get; set; }
        public DbSet<WatchedItem> WatchedItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WatchlistItem>()
                .HasOne(w => w.User)
                .WithMany(u => u.Watchlist)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WatchedItem>()
                .HasOne(w => w.User)
                .WithMany(u => u.WatchedList)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WatchlistItem>()
                .HasIndex(w => new { w.UserId, w.ImdbId })
                .IsUnique();

            modelBuilder.Entity<WatchedItem>()
                .HasIndex(w => new { w.UserId, w.ImdbId })
                .IsUnique();
        }
    }
}