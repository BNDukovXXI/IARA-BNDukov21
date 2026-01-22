# IARA System Database Schema

This document visualizes the database schema for the IARA (Executive Agency for Fisheries and Aquaculture) Information System.

## Entity Relationship Diagram

```mermaid
erDiagram
    Person ||--o{ Ship : owns
    Person ||--o{ Ship : captains
    Person ||--o{ Permit : holds
    Person ||--o{ FishingTrip : leads
    Person ||--o{ Ticket : owns

    Ship ||--o{ Permit : has
    Ship ||--o{ FishingTrip : makes
    Ship ||--o{ Inspection : inspected_by

    Permit {
        int Id
        string PermitNumber
        datetime ValidFrom
        datetime ValidTo
        bool IsSuspended
        string FishingGear
    }

    Ship {
        int Id
        string Name
        string CFR
        string ExternalMark
        string InternationalNumber
        double Length
        double Tonnage
    }

    Person {
        int Id
        string FirstName
        string LastName
        string EGN
        string Address
    }

    FishingTrip ||--o{ CatchEntry : logs
    FishingTrip ||--o{ UnloadingRecord : unloads

    FishingTrip {
        int Id
        datetime StartDate
        datetime EndDate
        string Status
        string FishingGear
    }

    CatchEntry {
        int Id
        string FishType
        double QuantityKg
    }

    UnloadingRecord ||--o{ FishTransportRecord : transports
    UnloadingRecord {
        int Id
        datetime UnloadingDate
        string Location
        string FishType
        double QuantityKg
        string BuyerName
    }

    Ticket ||--o{ RecCatch : logs
    Ticket ||--o{ Inspection : inspected_by

    Ticket {
        int Id
        string TicketType
        string AgeCategory
        decimal Price
        datetime ValidFrom
        datetime ValidTo
    }

    RecCatch {
        int Id
        datetime Date
        string FishType
        double QuantityKg
        string Location
    }

    Inspection ||--o| StoreInspection : details
    
    Inspection {
        int Id
        string InspectorName
        string InspectionType
        datetime InspectionDate
        string Location
        bool IsViolating
        string ViolationDescription
        decimal FineAmount
    }

    StoreInspection {
        int Id
        string StoreName
        string FishType
        double QuantityKg
    }
```

## Tables Overview

### Commercial Fishing
*   **Ships**: Registered fishing vessels.
*   **Permits**: Licenses authorizing ships to fish with specific gear.
*   **FishingTrips**: Logs of sea voyages, including dates and captains.
*   **CatchEntries**: Records of fish caught during a trip.
*   **UnloadingRecords**: Records of fish unloaded at port.
*   **FishTransportRecords**: Logistics of moving unloaded fish.

### Recreational Fishing
*   **Tickets**: Personal fishing licenses (Standard, Under14, Elderly, Disabled).
*   **RecCatches**: Catches logged by recreational fishermen (Date, Type, Quantity, Location).

### Control & Monitoring
*   **Inspections**: Checks performed by inspectors on Ships, Stores, or Recreational Fishermen. Checks for violations and issues fines.
*   **People**: Unified registry for Ship Owners, Captains, and Recreational Fishermen.
