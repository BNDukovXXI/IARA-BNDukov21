using System.ComponentModel.DataAnnotations;

namespace IaraSystem.Api.Data.Entities
{
    public class Ship
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string InternationalNumber { get; set; } // Международен номер
        public required string CallSign { get; set; } // Позивка
        public required string CFR { get; set; } // External Mark
        public required string ExternalMark { get; set; } // Маркировка
        public double Length { get; set; }
        public double Width { get; set; }
        public double Tonnage { get; set; }
        public double Draft { get; set; }
        public double EnginePower { get; set; }
        public required string FuelType { get; set; } 
        // Fuel consumption per hour (avg)
        public double FuelConsumption { get; set; } 

        public int OwnerId { get; set; }
        public Person Owner { get; set; } = null!;

        public int? CaptainId { get; set; } // Капитан на кораба
        public Person? Captain { get; set; }

        public List<Permit> Permits { get; set; } = new();
        public List<FishingTrip> FishingTrips { get; set; } = new();
        public List<Inspection> Inspections { get; set; } = new();
    }

    public class Person
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string EGN { get; set; }
        public string? Address { get; set; }

        public List<Ship> OwnedShips { get; set; } = new();
        public List<Ticket> Tickets { get; set; } = new();
    }

    public class Permit
    {
        public int Id { get; set; }
        public required string PermitNumber { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public bool IsSuspended { get; set; }
        public DateTime? SuspensionDate { get; set; } // Дата на отнемане
        public string? SuspensionReason { get; set; } // Причина за отнемане
        
        public int ShipId { get; set; }
        public Ship Ship { get; set; } = null!;

        public int CaptainId { get; set; }
        public Person Captain { get; set; } = null!;
        public string FishingGear { get; set; } = ""; // Comma separated
        public string FishingGearDetails { get; set; } = ""; // JSON с детайли за уредите
    }

    public class FishingTrip
    {
        public int Id { get; set; }
        public int ShipId { get; set; }
        public Ship Ship { get; set; } = null!;
        
        public int CaptainId { get; set; }
        public Person Captain { get; set; } = null!;
        
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; } // Nullable за активни излети
        
        public string FishingGear { get; set; } = ""; // Използвани уреди
        public string Status { get; set; } = "Active"; // Active, Completed
        
        public List<CatchEntry> Catches { get; set; } = new();
        public List<UnloadingRecord> UnloadingRecords { get; set; } = new();
    }

    public class CatchEntry
    {
        public int Id { get; set; }
        public int FishingTripId { get; set; }
        public FishingTrip FishingTrip { get; set; } = null!;

        public required string FishType { get; set; }
        public double QuantityKg { get; set; }
    }

    public class Ticket
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;

        public required string TicketType { get; set; } // "Standard", "Under14", "Elderly", "Disabled"
        public required string AgeCategory { get; set; } // "Under14", "Adult", "Elderly", "Disabled"
        public decimal Price { get; set; }
        public DateTime PurchaseDate { get; set; }
        public required string PurchaseMethod { get; set; } // "Online", "Office"
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string? TELKNumber { get; set; } // Номер на решение за ТЕЛК (за инвалиди)

        public List<RecCatch> RecCatches { get; set; } = new();
    }

    public class RecCatch
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }

        public DateTime Date { get; set; }
        public required string FishType { get; set; }
        public double QuantityKg { get; set; }
        public string? Location { get; set; }
    }

    public class Inspection
    {
        public int Id { get; set; }
        public int? ShipId { get; set; }
        public Ship? Ship { get; set; }
        
        public int? TicketId { get; set; } // За проверка на любителски билет
        public Ticket? Ticket { get; set; }
        
        public DateTime InspectionDate { get; set; }
        public required string InspectorName { get; set; }
        public required string InspectionType { get; set; } // "Ship", "Store", "Transport", "Recreational"
        public string Location { get; set; } = "";
        public bool IsViolating { get; set; }
        public string? ViolationDescription { get; set; }
        public string? ActNumber { get; set; } // Номер на акт при нарушение
        public decimal? FineAmount { get; set; }
    }

    // Нови entities за проследяване на рибата
    public class UnloadingRecord
    {
        public int Id { get; set; }
        public int FishingTripId { get; set; }
        public FishingTrip FishingTrip { get; set; } = null!;
        
        public DateTime UnloadingDate { get; set; }
        public required string Location { get; set; }
        public required string FishType { get; set; }
        public double QuantityKg { get; set; }
        public string? BuyerName { get; set; }
        
        public List<FishTransportRecord> TransportRecords { get; set; } = new();
    }

    public class FishTransportRecord
    {
        public int Id { get; set; }
        public int UnloadingRecordId { get; set; }
        public UnloadingRecord UnloadingRecord { get; set; } = null!;
        
        public required string VehicleNumber { get; set; }
        public required string DriverName { get; set; }
        public required string FromLocation { get; set; }
        public required string ToLocation { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public double QuantityKg { get; set; }
    }

    public class StoreInspection
    {
        public int Id { get; set; }
        public int InspectionId { get; set; }
        public Inspection Inspection { get; set; } = null!;
        
        public required string StoreName { get; set; }
        public required string StoreAddress { get; set; }
        public required string FishType { get; set; }
        public double QuantityKg { get; set; }
        public bool HasProperDocumentation { get; set; }
        public string? DocumentationNotes { get; set; }
    }
}
