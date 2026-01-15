using Microsoft.EntityFrameworkCore;
using IaraSystem.Api.Data.Entities;

namespace IaraSystem.Api.Data
{
    public class IaraContext : DbContext
    {
        public IaraContext(DbContextOptions<IaraContext> options) : base(options) { }

        public DbSet<Ship> Ships { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<Permit> Permits { get; set; }
        public DbSet<FishingTrip> FishingTrips { get; set; }
        public DbSet<CatchEntry> CatchEntries { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<RecCatch> RecCatches { get; set; }
        public DbSet<Inspection> Inspections { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ship>()
                .HasOne(s => s.Owner)
                .WithMany(p => p.OwnedShips)
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permit>()
                .HasOne(p => p.Ship)
                .WithMany(s => s.Permits)
                .HasForeignKey(p => p.ShipId);

             modelBuilder.Entity<FishingTrip>()
                .HasOne(t => t.Ship)
                .WithMany(s => s.FishingTrips)
                .HasForeignKey(t => t.ShipId);
        }
    }
}
