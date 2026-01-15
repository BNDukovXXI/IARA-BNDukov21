using IaraSystem.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace IaraSystem.Api.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IaraContext context)
        {
            context.Database.EnsureCreated();

            // Check if we need to re-seed (simple logic: if only small amount of ships, seed more)
            if (context.Ships.Count() > 5)
            {
                return;   // DB has been seeded sufficiently
            }
            
            // Clear existing data to ensure clean state for this request if partial
            // Note: In production use migrations, here for demo we might just add if missing. 
            // But let's assume we want to append or just ensure specific complex scenarios exist.
            
            // Let's create a robust set
            if (!context.People.Any())
            {
                var owners = new Person[]
                {
                    new Person { FirstName = "Ivan", LastName = "Petrov", EGN = "8001010000", Address = "Varna, Port 1" },
                    new Person { FirstName = "Georgi", LastName = "Dimitrov", EGN = "7505051111", Address = "Burgas, Port 2" },
                    new Person { FirstName = "Stoyan", LastName = "Kolev", EGN = "8808082222", Address = "Sozopol" },
                    new Person { FirstName = "Dimitar", LastName = "Berbatov", EGN = "8101309999", Address = "Sofia" }
                };
                context.People.AddRange(owners);
                context.SaveChanges();

                var captains = new Person[]
                {
                    new Person { FirstName = "Nikola", LastName = "Vaptsarov", EGN = "9002022222", Address = "Varna" },
                    new Person { FirstName = "Hristo", LastName = "Botev", EGN = "8901063333", Address = "Kalofer" }
                };
                context.People.AddRange(captains);
                context.SaveChanges();

                var ships = new Ship[]
                {
                    // Ship 1: Active, efficient
                    new Ship { 
                        Name = "Varna Star", CFR = "BGR001", ExternalMark = "VN123", 
                        Length = 12.5, Width = 4.0, Tonnage = 15, Draft = 1.2, 
                        EnginePower = 200, FuelType = "Diesel", FuelConsumption = 10, OwnerId = owners[0].Id
                    },
                    // Ship 2: Expiring Permit soon
                    new Ship { 
                        Name = "Burgas Pearl", CFR = "BGR002", ExternalMark = "BS456", 
                        Length = 9.0, Width = 3.5, Tonnage = 8, Draft = 1.0, 
                        EnginePower = 150, FuelType = "Diesel", FuelConsumption = 8, OwnerId = owners[1].Id 
                    },
                    // Ship 3: Large vessel, high consumption
                    new Ship { 
                        Name = "Black Sea Titan", CFR = "BGR003", ExternalMark = "BS999", 
                        Length = 25.0, Width = 6.0, Tonnage = 50, Draft = 2.5, 
                        EnginePower = 500, FuelType = "Diesel", FuelConsumption = 40, OwnerId = owners[2].Id 
                    },
                    // Ship 4: Small boat, petrol
                    new Ship { 
                        Name = "Seahorse", CFR = "BGR004", ExternalMark = "SZ007", 
                        Length = 6.5, Width = 2.2, Tonnage = 2, Draft = 0.5, 
                        EnginePower = 60, FuelType = "Petrol", FuelConsumption = 5, OwnerId = owners[0].Id 
                    }
                };
                context.Ships.AddRange(ships);
                context.SaveChanges();

                var permits = new Permit[]
                {
                    // Active permit for Varna Star
                    new Permit { PermitNumber = "P001", ValidFrom = DateTime.Now.AddMonths(-5), ValidTo = DateTime.Now.AddMonths(5), IsSuspended = false, ShipId = ships[0].Id, CaptainId = captains[0].Id, FishingGear = "Trawl Nets" },
                    // Expiring permit for Burgas Pearl (expires in 10 days)
                    new Permit { PermitNumber = "P002", ValidFrom = DateTime.Now.AddMonths(-11), ValidTo = DateTime.Now.AddDays(10), IsSuspended = false, ShipId = ships[1].Id, CaptainId = owners[1].Id, FishingGear = "Longline" },
                    // Valid permit for Titan
                    new Permit { PermitNumber = "P003", ValidFrom = DateTime.Now.AddMonths(-2), ValidTo = DateTime.Now.AddYears(1), IsSuspended = false, ShipId = ships[2].Id, CaptainId = captains[1].Id, FishingGear = "Purse Seine" },
                };
                context.Permits.AddRange(permits);
                context.SaveChanges();

                // Trips
                var trips = new List<FishingTrip>();
                // Varna Star trips (Efficient)
                trips.Add(new FishingTrip { ShipId = ships[0].Id, StartDate = DateTime.Now.AddDays(-20), EndDate = DateTime.Now.AddDays(-20).AddHours(10) }); // 10h
                trips.Add(new FishingTrip { ShipId = ships[0].Id, StartDate = DateTime.Now.AddDays(-15), EndDate = DateTime.Now.AddDays(-15).AddHours(12) }); // 12h
                
                // Burgas Pearl trips
                trips.Add(new FishingTrip { ShipId = ships[1].Id, StartDate = DateTime.Now.AddDays(-5), EndDate = DateTime.Now.AddDays(-5).AddHours(5) }); // 5h

                // Titan trips (High catch but high fuel)
                trips.Add(new FishingTrip { ShipId = ships[2].Id, StartDate = DateTime.Now.AddDays(-10), EndDate = DateTime.Now.AddDays(-8) }); // 48h trip

                context.FishingTrips.AddRange(trips);
                context.SaveChanges();

                var catches = new List<CatchEntry>();
                catches.Add(new CatchEntry { FishingTripId = trips[0].Id, FishType = "Mackerel", QuantityKg = 200 });
                catches.Add(new CatchEntry { FishingTripId = trips[1].Id, FishType = "Turbot", QuantityKg = 50 });
                catches.Add(new CatchEntry { FishingTripId = trips[2].Id, FishType = "Sprat", QuantityKg = 100 });
                catches.Add(new CatchEntry { FishingTripId = trips[3].Id, FishType = "Bonito", QuantityKg = 2000 }); // Huge catch for Titan

                context.CatchEntries.AddRange(catches);
                context.SaveChanges();

                // Recreational
                var recFishermen = new Person[] {
                    new Person { FirstName = "Petar", LastName = "Ribarya", EGN = "6006063333" },
                    new Person { FirstName = "Maria", LastName = "Ivanova", EGN = "8505054444" },
                    new Person { FirstName = "Todor", LastName = "Kolev", EGN = "7007075555" },
                    new Person { FirstName = "Kozil", LastName = "Petrov", EGN = "9009096666" },
                    new Person { FirstName = "Itso", LastName = "Rayata", EGN = "8808087777" }
                };
                context.People.AddRange(recFishermen);
                context.SaveChanges();

                var tickets = new Ticket[] {
                    new Ticket { PersonId = recFishermen[0].Id, TicketType = "Standard", Price = 25, ValidFrom = DateTime.Now.AddMonths(-1), ValidTo = DateTime.Now.AddMonths(11) },
                    new Ticket { PersonId = recFishermen[1].Id, TicketType = "Under14", Price = 0, ValidFrom = DateTime.Now.AddMonths(-2), ValidTo = DateTime.Now.AddMonths(10) },
                    new Ticket { PersonId = recFishermen[2].Id, TicketType = "Elderly", Price = 15, ValidFrom = DateTime.Now.AddMonths(-3), ValidTo = DateTime.Now.AddMonths(9) },
                    new Ticket { PersonId = recFishermen[3].Id, TicketType = "Standard", Price = 25, ValidFrom = DateTime.Now.AddMonths(-1), ValidTo = DateTime.Now.AddMonths(11) },
                    new Ticket { PersonId = recFishermen[4].Id, TicketType = "Standard", Price = 25, ValidFrom = DateTime.Now.AddMonths(-5), ValidTo = DateTime.Now.AddMonths(7) }
                };
                context.Tickets.AddRange(tickets);
                context.SaveChanges();

                var recCatches = new List<RecCatch>();
                // Petar is good
                recCatches.Add(new RecCatch { TicketId = tickets[0].Id, Date = DateTime.Now.AddDays(-10), FishType = "Carp", QuantityKg = 15 });
                recCatches.Add(new RecCatch { TicketId = tickets[0].Id, Date = DateTime.Now.AddDays(-5), FishType = "Trout", QuantityKg = 8 });
                // Maria caught a little
                recCatches.Add(new RecCatch { TicketId = tickets[1].Id, Date = DateTime.Now.AddDays(-2), FishType = "Perch", QuantityKg = 2 });
                // Todor is champion
                recCatches.Add(new RecCatch { TicketId = tickets[2].Id, Date = DateTime.Now.AddDays(-20), FishType = "Catfish", QuantityKg = 35 });
                // Kozil catches
                recCatches.Add(new RecCatch { TicketId = tickets[3].Id, Date = DateTime.Now.AddDays(-3), FishType = "Pike", QuantityKg = 12 });
                // Itso Rayata - Big catch
                recCatches.Add(new RecCatch { TicketId = tickets[4].Id, Date = DateTime.Now.AddDays(-15), FishType = "Carp", QuantityKg = 40 });

                context.RecCatches.AddRange(recCatches);
                context.SaveChanges();

                // Inspections
                var inspections = new Inspection[] {
                    new Inspection { ShipId = ships[0].Id, InspectionDate = DateTime.Now.AddMonths(-1), InspectorName = "Insp. Gadget", Location = "Varna Port", IsViolating = false },
                    new Inspection { ShipId = ships[1].Id, InspectionDate = DateTime.Now.AddDays(-2), InspectorName = "Insp. Clouseau", Location = "Burgas Bay", IsViolating = true, ViolationDescription = "Expired fire extinguisher", FineAmount = 500 }
                };
                context.Inspections.AddRange(inspections);
                context.SaveChanges();
            }
        }
    }
}
