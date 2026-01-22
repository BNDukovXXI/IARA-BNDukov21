using IaraSystem.Api.Data.Entities;

namespace IaraSystem.Api.Interfaces
{
    public interface IFishingTripService
    {
        Task<List<FishingTrip>> GetAllTripsAsync();
        Task<FishingTrip?> GetTripByIdAsync(int id);
        Task<FishingTrip> CreateTripAsync(FishingTrip trip);
        Task<FishingTrip?> UpdateTripAsync(int id, FishingTrip trip);
        Task<FishingTrip?> CompleteTripAsync(int id);
        Task<CatchEntry> AddCatchEntryAsync(int tripId, CatchEntry catchEntry);
    }
}
