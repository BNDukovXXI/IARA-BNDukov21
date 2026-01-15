using System.ComponentModel.DataAnnotations;

namespace IaraSystem.Api.Data.Entities
{
    public class Ship
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string CFR { get; set; } // External Mark
        public required string ExternalMark { get; set; }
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
        
        public int ShipId { get; set; }
        public Ship Ship { get; set; } = null!;

        public int CaptainId { get; set; }
        public Person Captain { get; set; } = null!;
        public string FishingGear { get; set; } = ""; // Comma separated or JSON
    }

    public class FishingTrip
    {
        public int Id { get; set; }
        public int ShipId { get; set; }
        public Ship Ship { get; set; } = null!;
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public List<CatchEntry> Catches { get; set; } = new();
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
        public decimal Price { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }

        public List<RecCatch> RecCatches { get; set; } = new();
    }

    public class RecCatch
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        public DateTime Date { get; set; }
        public required string FishType { get; set; }
        public double QuantityKg { get; set; }
    }

    public class Inspection
    {
        public int Id { get; set; }
        public int? ShipId { get; set; }
        public Ship? Ship { get; set; }
        
        public DateTime InspectionDate { get; set; }
        public required string InspectorName { get; set; }
        public string Location { get; set; } = "";
        public bool IsViolating { get; set; }
        public string? ViolationDescription { get; set; }
        public decimal? FineAmount { get; set; }
    }
}
