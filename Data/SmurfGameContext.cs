using Microsoft.EntityFrameworkCore;
using SmurfGame.Models;

namespace SmurfGame.Data
{
    public class SmurfGameContext : DbContext
    {
        public SmurfGameContext(DbContextOptions<SmurfGameContext> options)
            : base(options)
        {
        }

        public DbSet<Village> Villages { get; set; }
        public DbSet<Smurf> Smurfs { get; set; }
        public DbSet<Mission> Missions { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Enemy> Enemies { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<SmurfMission> SmurfMissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure InventoryItem composite key (Smurf-Item junction table)
            modelBuilder.Entity<InventoryItem>()
                .HasKey(ii => new { ii.SmurfId, ii.ItemId });

            // Configure SmurfMission composite key (Smurf-Mission junction table)
            modelBuilder.Entity<SmurfMission>()
                .HasKey(sm => new { sm.SmurfId, sm.MissionId });

            // Configure Village (1) -> Smurf (many)
            // One Village has many Smurfs
            // If a Village is deleted, Smurfs are NOT deleted (Restrict)
            modelBuilder.Entity<Smurf>()
                .HasOne(s => s.Village)
                .WithMany(v => v.Smurfs)
                .HasForeignKey(s => s.VillageId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Smurf (many) -> InventoryItem (many) via junction
            // One Smurf has many InventoryItems
            // If a Smurf is deleted, its InventoryItems are cascade deleted
            modelBuilder.Entity<InventoryItem>()
                .HasOne(ii => ii.Smurf)
                .WithMany(s => s.InventoryItems)
                .HasForeignKey(ii => ii.SmurfId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Item (1) -> InventoryItem (many)
            // One Item has many InventoryItems
            // If an Item is deleted, its InventoryItems are cascade deleted
            modelBuilder.Entity<InventoryItem>()
                .HasOne(ii => ii.Item)
                .WithMany(i => i.InventoryItems)
                .HasForeignKey(ii => ii.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Smurf (many) -> SmurfMission (many) via junction
            // One Smurf has many SmurfMissions
            // If a Smurf is deleted, its SmurfMissions are cascade deleted
            modelBuilder.Entity<SmurfMission>()
                .HasOne(sm => sm.Smurf)
                .WithMany(s => s.SmurfMissions)
                .HasForeignKey(sm => sm.SmurfId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Mission (1) -> SmurfMission (many)
            // One Mission has many SmurfMissions
            // If a Mission is deleted, its SmurfMissions are cascade deleted
            modelBuilder.Entity<SmurfMission>()
                .HasOne(sm => sm.Mission)
                .WithMany(m => m.SmurfMissions)
                .HasForeignKey(sm => sm.MissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Mission (1) -> Enemy (many)
            // One Mission has many Enemies
            // If a Mission is deleted, its Enemies are cascade deleted
            modelBuilder.Entity<Enemy>()
                .HasOne(e => e.Mission)
                .WithMany(m => m.Enemies)
                .HasForeignKey(e => e.MissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
