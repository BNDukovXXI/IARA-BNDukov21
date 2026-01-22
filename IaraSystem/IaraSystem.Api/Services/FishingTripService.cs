using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Services
{
    public class FishingTripService : IFishingTripService
    {
        private readonly IaraContext _context;

        public FishingTripService(IaraContext context)
        {
            _context = context;
        }

        public async Task<List<FishingTrip>> GetAllTripsAsync()
        {
            return await _context.FishingTrips
                .Include(t => t.Ship)
                .Include(t => t.Captain)
                .Include(t => t.Catches)
                .OrderByDescending(t => t.StartDate)
                .ToListAsync();
        }

        public async Task<FishingTrip?> GetTripByIdAsync(int id)
        {
            return await _context.FishingTrips
                .Include(t => t.Ship)
                .Include(t => t.Captain)
                .Include(t => t.Catches)
                .Include(t => t.UnloadingRecords)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<FishingTrip> CreateTripAsync(FishingTrip trip)
        {
            trip.Status = "Active";
            trip.StartDate = DateTime.Now;
            
            _context.FishingTrips.Add(trip);
            await _context.SaveChangesAsync();
            return trip;
        }

        public async Task<FishingTrip?> UpdateTripAsync(int id, FishingTrip trip)
        {
            var existing = await _context.FishingTrips.FindAsync(id);
            if (existing == null) return null;

            existing.ShipId = trip.ShipId;
            existing.CaptainId = trip.CaptainId;
            existing.FishingGear = trip.FishingGear;
            existing.EndDate = trip.EndDate;
            existing.Status = trip.Status;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<FishingTrip?> CompleteTripAsync(int id)
        {
            var trip = await _context.FishingTrips.FindAsync(id);
            if (trip == null) return null;

            trip.Status = "Completed";
            trip.EndDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return trip;
        }

        public async Task<CatchEntry> AddCatchEntryAsync(int tripId, CatchEntry catchEntry)
        {
            var trip = await _context.FishingTrips.FindAsync(tripId);
            if (trip == null)
                throw new ArgumentException("Fishing trip not found");

            catchEntry.FishingTripId = tripId;
            _context.CatchEntries.Add(catchEntry);
            await _context.SaveChangesAsync();
            
            return catchEntry;
        }
    }
}
