using IaraSystem.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IaraSystem.Api.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IaraContext context)
        {
            context.Database.EnsureCreated();

            // Prevent re-seeding if data exists
            if (context.Ships.Any())
            {
                return;
            }

            var random = new Random();

            // 1. People (Owners, Captains, Fishermen)
            var people = new List<Person>();
            var firstNames = new[] { "Георги", "Иван", "Димитър", "Никола", "Петър", "Христо", "Стоян", "Тодор", "Михаил", "Ангел", "Борис", "Кирил" };
            var lastNames = new[] { "Иванов", "Петров", "Димитров", "Николов", "Стоянов", "Христов", "Тодоров", "Ангелов", "Борисов", "Георгиев" };
            var cities = new[] { "Варна", "Бургас", "Созопол", "Несебър", "Балчик", "Каварна", "Поморие", "София", "Пловдив" };

            // Generate 50 people
            for (int i = 0; i < 50; i++)
            {
                people.Add(new Person
                {
                    FirstName = firstNames[random.Next(firstNames.Length)],
                    LastName = lastNames[random.Next(lastNames.Length)],
                    EGN = $"{random.Next(50, 99)}{random.Next(1, 13):D2}{random.Next(1, 29):D2}{random.Next(1000, 9999)}",
                    Address = $"{cities[random.Next(cities.Length)]}, ул. {random.Next(1, 100)}"
                });
            }
            context.People.AddRange(people);
            context.SaveChanges();

            // Separate into roles
            var owners = people.Take(10).ToList();
            var captains = people.Skip(10).Take(10).ToList();
            var fishermen = people.Skip(20).ToList();

            // 2. Ships
            var ships = new List<Ship>();
            var shipNames = new[] { "Черно Море", "Нептун", "Посейдон", "Варна Стар", "Бургас Пърл", "Делфин", "Акула", "Русалка", "Тритон", "Одисей", "Морски Вълк", "Моряк" };
            
            for (int i = 0; i < 15; i++)
            {
                // Ensure CaptainId is set
                var captainId = captains[random.Next(captains.Count)].Id;

                ships.Add(new Ship
                {
                    Name = $"{shipNames[random.Next(shipNames.Length)]} {random.Next(1, 100)}",
                    InternationalNumber = $"IMO{random.Next(1000000, 9999999)}",
                    CallSign = $"LZ{((char)random.Next('A', 'Z'))}{((char)random.Next('A', 'Z'))}{random.Next(10, 99)}",
                    CFR = $"BGR{random.Next(1000, 9999)}",
                    ExternalMark = $"{(random.Next(0, 2) == 0 ? "VN" : "BS")}{random.Next(100, 999)}",
                    Length = random.NextDouble() * 20 + 5, // 5-25m
                    Width = random.NextDouble() * 6 + 2, // 2-8m
                    Tonnage = random.Next(5, 100),
                    Draft = random.NextDouble() * 3 + 0.5,
                    EnginePower = random.Next(50, 800),
                    FuelType = random.NextDouble() > 0.2 ? "Diesel" : "Petrol",
                    FuelConsumption = random.Next(5, 50),
                    OwnerId = owners[random.Next(owners.Count)].Id,
                    CaptainId = captainId
                });
            }
            context.Ships.AddRange(ships);
            context.SaveChanges();

            // 3. Permits
            var permits = new List<Permit>();
            var gears = new[] { "Трал", "Парагада", "Гъргър", "Хрилни мрежи", "Капани" };

            foreach (var ship in ships)
            {
                // Active permit
                permits.Add(new Permit
                {
                    PermitNumber = $"P{random.Next(10000, 99999)}",
                    ValidFrom = DateTime.Now.AddMonths(-random.Next(1, 12)),
                    ValidTo = DateTime.Now.AddMonths(random.Next(1, 12)),
                    IsSuspended = false,
                    ShipId = ship.Id,
                    CaptainId = (int)ship.CaptainId!, // Cast nullable int? to int
                    FishingGear = gears[random.Next(gears.Length)],
                    FishingGearDetails = "{}"
                });

                // Some expired or expiring permits
                if (random.NextDouble() > 0.7)
                {
                    permits.Add(new Permit
                    {
                        PermitNumber = $"P{random.Next(10000, 99999)}",
                        ValidFrom = DateTime.Now.AddMonths(-24),
                        ValidTo = DateTime.Now.AddDays(random.Next(-5, 10)), // Expired or expiring soon
                        IsSuspended = false,
                        ShipId = ship.Id,
                        CaptainId = (int)ship.CaptainId!,
                        FishingGear = gears[random.Next(gears.Length)],
                        FishingGearDetails = "{}"
                    });
                }
            }
            context.Permits.AddRange(permits);
            context.SaveChanges();

            // 4. Fishing Trips & Catches
            var trips = new List<FishingTrip>();
            var fishTypes = new[] { "Скумрия", "Калкан", "Цаца", "Паламуд", "Лефер", "Попчета", "Акула" };

            foreach (var ship in ships)
            {
                // 5-10 trips per ship
                int tripsCount = random.Next(5, 11);
                var shipPermit = permits.First(p => p.ShipId == ship.Id);

                for (int i = 0; i < tripsCount; i++)
                {
                    var startDate = DateTime.Now.AddDays(-random.Next(1, 365));
                    var durationHours = random.Next(4, 48);
                    
                    bool isActive = random.NextDouble() > 0.9; // 10% chance to be active
                    if (isActive) startDate = DateTime.Now.AddHours(-random.Next(1, 10)); // Started recently

                    var trip = new FishingTrip
                    {
                        ShipId = ship.Id,
                        CaptainId = (int)ship.CaptainId!,
                        StartDate = startDate,
                        EndDate = isActive ? null : startDate.AddHours(durationHours),
                        FishingGear = shipPermit.FishingGear,
                        Status = isActive ? "Active" : "Completed"
                    };
                    trips.Add(trip);
                }
            }
            context.FishingTrips.AddRange(trips);
            context.SaveChanges();

            var catches = new List<CatchEntry>();
            foreach (var trip in trips)
            {
                // 1-3 catches per trip (even active ones can have catches logged)
                int catchCount = random.Next(1, 4);
                for (int i = 0; i < catchCount; i++)
                {
                    catches.Add(new CatchEntry
                    {
                        FishingTripId = trip.Id,
                        FishType = fishTypes[random.Next(fishTypes.Length)],
                        QuantityKg = random.Next(10, 500)
                    });
                }
            }
            context.CatchEntries.AddRange(catches);
            context.SaveChanges();

            // 5. Tickets (Recreational)
            var tickets = new List<Ticket>();
            var ticketTypes = new[] { "Standard", "Under14", "Elderly", "Disabled" };

            foreach (var person in fishermen)
            {
                string type = ticketTypes[random.Next(ticketTypes.Length)];
                decimal price = type switch { "Standard" => 25m, "Under14" => 0m, "Elderly" => 15m, "Disabled" => 0m, _ => 25m };
                
                tickets.Add(new Ticket
                {
                    PersonId = person.Id,
                    TicketType = type,
                    AgeCategory = type == "Standard" ? "Adult" : type,
                    Price = price,
                    PurchaseDate = DateTime.Now.AddMonths(-random.Next(1, 6)),
                    PurchaseMethod = random.NextDouble() > 0.5 ? "Online" : "Office",
                    ValidFrom = DateTime.Now.AddMonths(-random.Next(1, 6)),
                    ValidTo = DateTime.Now.AddMonths(random.Next(1, 6)),
                    TELKNumber = type == "Disabled" ? $"ТЕЛК-{random.Next(1000,9999)}" : null
                });
            }
            context.Tickets.AddRange(tickets);
            context.SaveChanges();

            // 6. Recreational Catches
            var recCatches = new List<RecCatch>();
            var recFish = new[] { "Шаран", "Пъстърва", "Костур", "Сом", "Щука", "Лин" };

            foreach (var ticket in tickets)
            {
                // 0-5 catches per ticket
                int count = random.Next(0, 6);
                for (int i = 0; i < count; i++)
                {
                    recCatches.Add(new RecCatch
                    {
                        TicketId = ticket.Id,
                        Date = DateTime.Now.AddDays(-random.Next(1, 30)),
                        FishType = recFish[random.Next(recFish.Length)],
                        QuantityKg = random.NextDouble() * 10 + 0.5 // 0.5 - 10kg
                    });
                }
            }
            context.RecCatches.AddRange(recCatches);
            context.SaveChanges();

            // 7. Inspections
            var inspections = new List<Inspection>();
            var inspectorNames = new[] { "Инсп. Петров", "Инсп. Георгиев", "Инсп. Николов", "Инсп. Димитров", "Инсп. Стоянов" };

            // Ship inspections
            foreach (var ship in ships.Take(10))
            {
                bool violation = random.NextDouble() > 0.8; // 20% chance
                inspections.Add(new Inspection
                {
                    ShipId = ship.Id,
                    InspectionDate = DateTime.Now.AddDays(-random.Next(1, 60)),
                    InspectorName = inspectorNames[random.Next(inspectorNames.Length)],
                    InspectionType = "Ship",
                    Location = cities[random.Next(cities.Length)],
                    IsViolating = violation,
                    ViolationDescription = violation ? "Липсваща документация" : null,
                    ActNumber = violation ? $"АКТ-{random.Next(1000, 9999)}" : null,
                    FineAmount = violation ? random.Next(100, 2000) : null
                });
            }

            // Recreational inspections
            foreach (var ticket in tickets.Take(10))
            {
                bool violation = random.NextDouble() > 0.9;
                inspections.Add(new Inspection
                {
                    TicketId = ticket.Id,
                    InspectionDate = DateTime.Now.AddDays(-random.Next(1, 30)),
                    InspectorName = inspectorNames[random.Next(inspectorNames.Length)],
                    InspectionType = "Recreational",
                    Location = "Река/Езеро",
                    IsViolating = violation,
                    ViolationDescription = violation ? "Улов на забранена риба" : null,
                    ActNumber = violation ? $"АКТ-{random.Next(5000, 9999)}" : null,
                    FineAmount = violation ? random.Next(50, 500) : null
                });
            }

            context.Inspections.AddRange(inspections);
            context.SaveChanges();
        }
    }
}
