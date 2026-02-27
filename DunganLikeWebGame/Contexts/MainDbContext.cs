using DunganLikeWebGame.Entities;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Contexts
{
    public class MainDbContext : DbContext
    {
        public MainDbContext(DbContextOptions<MainDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<LootCrate> LootCrates { get; set; }
        public DbSet<PuckOwned> OwnedPucks { get; set; }
        public DbSet<PuckLootCrate> LootCratePucks { get; set; }
        public DbSet<PuckDefinition> PuckDefinitions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //User
            modelBuilder.Entity<User>()
                .HasOne(a => a.Account)
                .WithOne() 
                .HasForeignKey<User>(u => u.AccountId);

            modelBuilder.Entity<User>()
                .HasMany(p => p.Pucks)
                .WithOne(u => u.Owner)
                .HasForeignKey(u => u.OwnerId);

            //Match
            modelBuilder.Entity<Match>()
                .HasOne(u => u.ParticipantUserOne)
                .WithMany()
                .HasForeignKey(m => m.ParticipantOneUserId);

            modelBuilder.Entity<Match>()
                .HasOne(u => u.ParticipantUserTwo)
                .WithMany()
                .HasForeignKey(m => m.ParticipantTwoUserId);

            modelBuilder.Entity<Match>()
                .HasMany(m => m.Moves)
                .WithOne(m => m.Match)
                .HasForeignKey(m => m.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            //Puck
            modelBuilder.Entity<PuckOwned>()
                .HasOne(d => d.PuckDefinition)
                .WithMany()
                .HasForeignKey(p => p.PuckDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            //Lootcrate
            modelBuilder.Entity<LootCrate>()
                .HasMany(c => c.LootCratePucks)
                .WithOne(p => p.LootCrate)
                .HasForeignKey(p => p.LootCrateId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}