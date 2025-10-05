using Microsoft.EntityFrameworkCore;
using PixelGamesV1.Models;
using PixelGamesV1.Services;

namespace PixelGamesV1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<GamePrice> GamePrices { get; set; }
        public DbSet<GameUpdateHistory> GameUpdateHistories { get; set; }
        public DbSet<ParsingTask> ParsingTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Game configuration
            modelBuilder.Entity<Game>(entity =>
            {
                entity.HasIndex(e => e.SteamAppId).IsUnique();
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.CardStatus);
                entity.HasIndex(e => e.CreatedAt);
            });

            // GamePrice configuration
            modelBuilder.Entity<GamePrice>(entity =>
            {
                entity.HasIndex(e => new { e.GameId, e.Region, e.Currency });
                entity.HasIndex(e => e.PriceFetchedAt);
                
                entity.HasOne(p => p.Game)
                    .WithMany(g => g.Prices)
                    .HasForeignKey(p => p.GameId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // GameUpdateHistory configuration
            modelBuilder.Entity<GameUpdateHistory>(entity =>
            {
                entity.HasIndex(e => e.GameId);
                entity.HasIndex(e => e.UpdatedAt);
                
                entity.HasOne(h => h.Game)
                    .WithMany(g => g.UpdateHistory)
                    .HasForeignKey(h => h.GameId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<ParsingTask>(entity =>
            {
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.ScheduledTime);
            });
        }
    }
}