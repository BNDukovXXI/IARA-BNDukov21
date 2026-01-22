using IaraSystem.Api.Data;
using IaraSystem.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Interfaces
{
    public interface IPermitService
    {
        Task<List<Permit>> GetAllPermitsAsync();
        Task<Permit?> GetPermitByIdAsync(int id);
        Task<Permit> CreatePermitAsync(Permit permit);
        Task<Permit?> UpdatePermitAsync(int id, Permit permit);
        Task<bool> DeletePermitAsync(int id);
        Task<List<ExpiringPermit>> GetExpiringPermitsAsync(int daysAhead = 30);
        Task<Permit?> SuspendPermitAsync(int id, string reason);
        Task<bool> ValidatePermitAsync(int permitId);
    }

    public class ExpiringPermit
    {
        public int PermitId { get; set; }
        public required string PermitNumber { get; set; }
        public required string ShipName { get; set; }
        public required string OwnerName { get; set; }
        public DateTime ValidTo { get; set; }
        public int DaysUntilExpiration { get; set; }
    }
}
