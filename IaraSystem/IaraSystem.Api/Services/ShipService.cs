using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Services
{
    public class ShipService : IShipService
    {
        private readonly IaraContext _context;

        public ShipService(IaraContext context)
        {
            _context = context;
        }

        public async Task<List<Ship>> GetAllShipsAsync()
        {
            return await _context.Ships.Include(s => s.Owner).ToListAsync();
        }

        public async Task<Ship?> GetShipByIdAsync(int id)
        {
            return await _context.Ships
                .Include(s => s.Owner)
                .Include(s => s.Permits)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Ship> CreateShipAsync(Ship ship)
        {
            _context.Ships.Add(ship);
            await _context.SaveChangesAsync();
            return ship;
        }

        public async Task UpdateShipAsync(int id, Ship ship)
        {
            if (id != ship.Id) throw new ArgumentException("ID mismatch");

            var existing = await _context.Ships.FindAsync(id);
            if (existing == null) throw new KeyNotFoundException($"Ship {id} not found");

            // Update properties
            existing.Name = ship.Name;
            existing.CFR = ship.CFR;
            existing.ExternalMark = ship.ExternalMark;
            // ... map other properties or use AutoMapper ideally
            
            await _context.SaveChangesAsync();
        }

        public async Task<List<Ship>> GetShipsWithExpiringPermitsAsync(int days)
        {
            var expiryDate = DateTime.Now.AddDays(days);
            var today = DateTime.Now;

            // Permits expiring between now and given days
            return await _context.Ships
                .Include(s => s.Permits)
                .Where(s => s.Permits.Any(p => p.ValidTo > today && p.ValidTo <= expiryDate))
                .ToListAsync();
        }
    }
}
