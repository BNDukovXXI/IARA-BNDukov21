using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
using IaraSystem.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Services
{
    public class PermitService : IPermitService
    {
        private readonly IaraContext _context;

        public PermitService(IaraContext context)
        {
            _context = context;
        }

        public async Task<List<Permit>> GetAllPermitsAsync()
        {
            return await _context.Permits
                .Include(p => p.Ship)
                .Include(p => p.Captain)
                .OrderByDescending(p => p.ValidTo)
                .ToListAsync();
        }

        public async Task<Permit?> GetPermitByIdAsync(int id)
        {
            return await _context.Permits
                .Include(p => p.Ship)
                .Include(p => p.Captain)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Permit> CreatePermitAsync(Permit permit)
        {
            _context.Permits.Add(permit);
            await _context.SaveChangesAsync();
            return permit;
        }

        public async Task<Permit?> UpdatePermitAsync(int id, Permit permit)
        {
            var existing = await _context.Permits.FindAsync(id);
            if (existing == null) return null;

            existing.PermitNumber = permit.PermitNumber;
            existing.ValidFrom = permit.ValidFrom;
            existing.ValidTo = permit.ValidTo;
            existing.IsSuspended = permit.IsSuspended;
            existing.SuspensionDate = permit.SuspensionDate;
            existing.SuspensionReason = permit.SuspensionReason;
            existing.ShipId = permit.ShipId;
            existing.CaptainId = permit.CaptainId;
            existing.FishingGear = permit.FishingGear;
            existing.FishingGearDetails = permit.FishingGearDetails;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeletePermitAsync(int id)
        {
            var permit = await _context.Permits.FindAsync(id);
            if (permit == null) return false;

            _context.Permits.Remove(permit);
            await _context.SaveChangesAsync();
            return true;
        }

        // Справка 1: Изтичащи разрешителни в следващите N дни
        public async Task<List<ExpiringPermit>> GetExpiringPermitsAsync(int daysAhead = 30)
        {
            var today = DateTime.Now;
            var futureDate = today.AddDays(daysAhead);

            var permits = await _context.Permits
                .Include(p => p.Ship)
                    .ThenInclude(s => s.Owner)
                .Where(p => p.ValidTo >= today && p.ValidTo <= futureDate && !p.IsSuspended)
                .ToListAsync();

            var expiringPermits = permits.Select(p => new ExpiringPermit
            {
                PermitId = p.Id,
                PermitNumber = p.PermitNumber,
                ShipName = p.Ship.Name,
                OwnerName = p.Ship.Owner.FirstName + " " + p.Ship.Owner.LastName,
                ValidTo = p.ValidTo,
                DaysUntilExpiration = (int)(p.ValidTo - today).TotalDays
            })
            .OrderBy(p => p.DaysUntilExpiration)
            .ToList();

            return expiringPermits;
        }

        public async Task<Permit?> SuspendPermitAsync(int id, string reason)
        {
            var permit = await _context.Permits.FindAsync(id);
            if (permit == null) return null;

            permit.IsSuspended = true;
            permit.SuspensionDate = DateTime.Now;
            permit.SuspensionReason = reason;

            await _context.SaveChangesAsync();
            return permit;
        }

        public async Task<bool> ValidatePermitAsync(int permitId)
        {
            var permit = await _context.Permits.FindAsync(permitId);
            if (permit == null) return false;

            return !permit.IsSuspended && permit.ValidTo >= DateTime.Now;
        }
    }
}
