using IaraSystem.Api.Data.Entities;

namespace IaraSystem.Api.Interfaces
{
    public interface IShipService
    {
        Task<List<Ship>> GetAllShipsAsync();
        Task<Ship?> GetShipByIdAsync(int id);
        Task<Ship> CreateShipAsync(Ship ship);
        Task UpdateShipAsync(int id, Ship ship);
        Task<List<Ship>> GetShipsWithExpiringPermitsAsync(int days);
    }
}
