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
        public DbSet<UnloadingRecord> UnloadingRecords { get; set; }
        public DbSet<FishTransportRecord> FishTransportRecords { get; set; }
        public DbSet<StoreInspection> StoreInspections { get; set; }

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

            // Ship Captain relationship
            modelBuilder.Entity<Ship>()
                .HasOne(s => s.Captain)
                .WithMany()
                .HasForeignKey(s => s.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);

            // FishingTrip Captain relationship
            modelBuilder.Entity<FishingTrip>()
                .HasOne(t => t.Captain)
                .WithMany()
                .HasForeignKey(t => t.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);

            // Permit Captain relationship
            modelBuilder.Entity<Permit>()
                .HasOne(p => p.Captain)
                .WithMany()
                .HasForeignKey(p => p.CaptainId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inspection Ticket relationship
            modelBuilder.Entity<Inspection>()
                .HasOne(i => i.Ticket)
                .WithMany()
                .HasForeignKey(i => i.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // UnloadingRecord relationship
            modelBuilder.Entity<UnloadingRecord>()
                .HasOne(u => u.FishingTrip)
                .WithMany(t => t.UnloadingRecords)
                .HasForeignKey(u => u.FishingTripId);

            // FishTransportRecord relationship
            modelBuilder.Entity<FishTransportRecord>()
                .HasOne(t => t.UnloadingRecord)
                .WithMany(u => u.TransportRecords)
                .HasForeignKey(t => t.UnloadingRecordId);

            // StoreInspection relationship
            modelBuilder.Entity<StoreInspection>()
                .HasOne(s => s.Inspection)
                .WithMany()
                .HasForeignKey(s => s.InspectionId);
        }
    }
}
