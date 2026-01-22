using IaraSystem.Api.Data;
using IaraSystem.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Services
{
    public class ReportService : IReportService
    {
        private readonly IaraContext _context;

        public ReportService(IaraContext context)
        {
            _context = context;
        }

        // Report 2: Top Recreational Fishermen (Last Year)
        public async Task<List<FishermanStats>> GetTopRecreationalFishermenAsync(int topN)
        {
            var oneYearAgo = DateTime.Now.AddYears(-1);
            
            var stats = await _context.RecCatches
                .Include(c => c.Ticket)
                .ThenInclude(t => t.Person)
                .Where(c => c.Date >= oneYearAgo)
                .GroupBy(c => new { c.Ticket.Person.FirstName, c.Ticket.Person.LastName, c.Ticket.Id })
                .Select(g => new FishermanStats
                {
                    Name = g.Key.FirstName + " " + g.Key.LastName,
                    TicketId = g.Key.Id.ToString(),
                    TotalCatchKg = g.Sum(c => c.QuantityKg)
                })
                .OrderByDescending(s => s.TotalCatchKg)
                .Take(topN)
                .ToListAsync();

            return stats;
        }

        // Report 3: Ship Statistics
        public async Task<List<ShipStatistics>> GetShipStatisticsAsync()
        {
            var ships = await _context.Ships
                .Include(s => s.FishingTrips.Where(t => t.Status == "Completed" && t.EndDate != null))
                .ThenInclude(t => t.Catches)
                .ToListAsync();

            var stats = ships.Select(s => {
                var trips = s.FishingTrips.Where(t => t.EndDate != null).ToList();
                if (!trips.Any()) 
                {
                    return new ShipStatistics 
                    { 
                        ShipName = s.Name,
                        AvgDurationHours = 0, MinDurationHours = 0, MaxDurationHours = 0,
                        AvgCatchKg = 0, MinCatchKg = 0, MaxCatchKg = 0,
                        TripCount = 0, TotalCatchKg = 0
                    };
                }

                var tripStats = trips.Select(t => new {
                    Duration = (t.EndDate!.Value - t.StartDate).TotalHours,
                    TotalCatch = t.Catches.Sum(c => c.QuantityKg)
                }).ToList();

                return new ShipStatistics
                {
                    ShipName = s.Name,
                    AvgDurationHours = tripStats.Average(t => t.Duration),
                    MinDurationHours = tripStats.Min(t => t.Duration),
                    MaxDurationHours = tripStats.Max(t => t.Duration),
                    AvgCatchKg = tripStats.Average(t => t.TotalCatch),
                    MinCatchKg = tripStats.Min(t => t.TotalCatch),
                    MaxCatchKg = tripStats.Max(t => t.TotalCatch),
                    TripCount = tripStats.Count(),
                    TotalCatchKg = tripStats.Sum(t => t.TotalCatch)
                };
            }).OrderByDescending(s => s.TotalCatchKg).ToList();

            return stats;
        }

        // Report 4: Carbon Footprint
        // Formula: TotalFuel / TotalCatch
        // Fuel = EngineConsumption * Duration
        public async Task<List<ShipCarbonFootprint>> GetCarbonFootprintAsync()
        {
            var ships = await _context.Ships
                .Include(s => s.FishingTrips)
                .ThenInclude(t => t.Catches)
                .Include(s => s.Permits)
                .Where(s => s.Permits.Any(p => p.ValidTo > DateTime.Now)) // Active permits only
                .ToListAsync();

            var result = new List<ShipCarbonFootprint>();

            foreach (var ship in ships)
            {
                var completedTrips = ship.FishingTrips.Where(t => t.EndDate != null).ToList();
                if (!completedTrips.Any()) continue;

                // Calculate total duration
                double totalHours = completedTrips.Sum(t => (t.EndDate!.Value - t.StartDate).TotalHours);
                double totalFuel = totalHours * ship.FuelConsumption;
                
                double totalCatch = completedTrips.SelectMany(t => t.Catches).Sum(c => c.QuantityKg);

                if (totalCatch > 0)
                {
                    result.Add(new ShipCarbonFootprint
                    {
                        ShipName = ship.Name,
                        CarbonFootprintPerKg = totalFuel / totalCatch
                    });
                }
            }

            return result.OrderBy(r => r.CarbonFootprintPerKg).ToList();
        }
    }
}
