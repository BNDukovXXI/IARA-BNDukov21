using IaraSystem.Api.Data.Entities;

namespace IaraSystem.Api.Interfaces
{
    public interface IReportService
    {
        Task<List<FishermanStats>> GetTopRecreationalFishermenAsync(int topN);
        Task<List<ShipStatistics>> GetShipStatisticsAsync();
        Task<List<ShipCarbonFootprint>> GetCarbonFootprintAsync();
    }

    public class FishermanStats
    {
        public required string Name { get; set; }
        public required string TicketId { get; set; }
        public double TotalCatchKg { get; set; }
    }

    public class ShipStatistics
    {
        public required string ShipName { get; set; }
        public double AvgDurationHours { get; set; }
        public double MinDurationHours { get; set; }
        public double MaxDurationHours { get; set; }
        public double AvgCatchKg { get; set; }
        public double MinCatchKg { get; set; }
        public double MaxCatchKg { get; set; }
        public int TripCount { get; set; }
        public double TotalCatchKg { get; set; }
    }

    public class ShipCarbonFootprint
    {
        public required string ShipName { get; set; }
        public double CarbonFootprintPerKg { get; set; }
    }
}
