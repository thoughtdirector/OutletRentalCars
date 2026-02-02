# Outlet Rental Cars API

RESTful API for vehicle search and reservation management built with .NET 8.0 and Clean Architecture.

## Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Technical Decisions](#technical-decisions)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Testing](#testing)
- [Test Data](#test-data)
- [Business Rules](#business-rules)
- [Project Structure](#project-structure)

---

## Overview

This API allows customers to search for available vehicles and create reservations. It implements all business rules from the Outlet Rental Cars domain:

- **Vehicle Search**: Find available vehicles by location and date range
- **Reservation Creation**: Book vehicles with automatic availability validation
- **Domain Events**: Generate events when reservations are created

---

## Architecture

The solution follows **Clean Architecture** with the following layers:

```
┌─────────────────────────────────────────────────────────┐
│                    OutletRentalCars.API                 │
│                 (Controllers, Middleware)               │
├─────────────────────────────────────────────────────────┤
│                OutletRentalCars.Application             │
│            (Commands, Queries, DTOs, Validators)        │
├─────────────────────────────────────────────────────────┤
│                  OutletRentalCars.Domain                │
│         (Entities, Value Objects, Events, Interfaces)   │
├─────────────────────────────────────────────────────────┤
│               OutletRentalCars.Infrastructure           │
│            (Repositories, DbContexts, Seeders)          │
├─────────────────────────────────────────────────────────┤
│                 OutletRentalCars.Framework              │
│                  (CQRS, Base Interfaces)                │
└─────────────────────────────────────────────────────────┘
```

---

## Technical Decisions

| Decision | Rationale |
|----------|-----------|
| **.NET 8.0** | Latest LTS version with C# 12 features (primary constructors, collection expressions) |
| **Clean Architecture** | Clear separation of concerns, testable, maintainable |
| **CQRS with MediatR** | Separates read/write operations, follows single responsibility |
| **MySQL** | Transactional data (Vehicles, Reservations) with EF Core |
| **MongoDB** | Catalog data (Markets, Locations, VehicleTypes) - flexible schema |
| **FluentValidation** | Declarative, testable validation rules |
| **Domain Events** | `VehicleReservedEvent` handled in-memory via MediatR |
| **Fixed Seed IDs** | Deterministic testing with known identifiers |
| **Primary Constructors** | Cleaner dependency injection (C# 12) |
| **Record Types** | Immutable DTOs and Value Objects |

### Design Patterns Applied

- **Repository Pattern**: Abstract data access
- **Unit of Work**: Transaction management
- **CQRS**: Command Query Responsibility Segregation
- **Domain Events**: Decouple domain logic
- **Value Objects**: `DateRange`, `Coordinates`

### Principles

- **SOLID**: Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- **DRY**: Don't Repeat Yourself
- **KISS**: Keep It Simple, Stupid

---

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/downloads)

---

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/OutletRentalCars.git
cd OutletRentalCars
```

### 2. Start Databases with Docker

```bash
docker-compose up -d
```

This starts:
- **MySQL** on port `3306`
- **MongoDB** on port `27017`

### 3. Run the Application

```bash
cd OutletRentalCars.API
dotnet run
```

The API will be available at:
- **HTTP**: http://localhost:5291
- **HTTPS**: https://localhost:7033
- **Swagger UI**: https://localhost:7033/swagger

### 4. Verify Seeding

On startup, the application automatically:
1. Applies EF Core migrations (creates MySQL tables)
2. Seeds MongoDB with Markets, Locations, and VehicleTypes
3. Seeds MySQL with Vehicles

You should see logs like:
```
info: OutletRentalCars.Infrastructure.Seeding.MongoDbSeeder[0]
      Seeded 3 markets
      Seeded 7 locations
      Seeded 10 vehicle types
info: OutletRentalCars.Infrastructure.Seeding.MySqlSeeder[0]
      Seeded 10 vehicles
```

---

## API Endpoints

### 1. Search Vehicles

**POST** `/api/vehicles/search`

Search for available vehicles by location and date range.

**Request:**
```json
{
  "pickupLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "returnLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "pickupDate": "2026-02-05T10:00:00Z",
  "returnDate": "2026-02-08T10:00:00Z"
}
```

**Response (200 OK):**
```json
[
  {
    "id": "20000000-0000-0000-0000-000000000001",
    "licensePlate": "ABC123",
    "vehicleTypeId": "10000000-0000-0000-0000-000000000001",
    "vehicleTypeName": "Economy",
    "category": "Economy",
    "passengerCapacity": 4,
    "transmission": "Automatic",
    "pricePerDay": 29.99,
    "currentLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
    "locationName": "JFK Airport",
    "status": "Available"
  }
]
```

### 2. Create Reservation

**POST** `/api/reservations`

Create a new vehicle reservation.

**Request:**
```json
{
  "vehicleId": "20000000-0000-0000-0000-000000000001",
  "pickupLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "returnLocationId": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
  "pickupDate": "2026-02-05T10:00:00Z",
  "returnDate": "2026-02-08T10:00:00Z",
  "customerName": "John Doe",
  "customerEmail": "john.doe@example.com"
}
```

**Response (201 Created):**
```json
{
  "id": "generated-reservation-id",
  "vehicleId": "20000000-0000-0000-0000-000000000001",
  "vehicleLicensePlate": "ABC123",
  "pickupLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "pickupLocationName": "JFK Airport",
  "returnLocationId": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
  "returnLocationName": "LaGuardia Airport",
  "pickupDate": "2026-02-05T10:00:00Z",
  "returnDate": "2026-02-08T10:00:00Z",
  "status": "Pending",
  "customerName": "John Doe",
  "customerEmail": "john.doe@example.com",
  "totalPrice": 89.97,
  "createdAt": "2026-02-02T12:00:00Z"
}
```

### 3. Get Reservation

**GET** `/api/reservations/{id}`

Retrieve a reservation by ID.

**Response (200 OK):**
```json
{
  "id": "reservation-id",
  "vehicleId": "20000000-0000-0000-0000-000000000001",
  "vehicleLicensePlate": "ABC123",
  ...
}
```

---

## Testing

### Run All Tests

```bash
dotnet test
```

### Run with Coverage

```bash
dotnet test --collect:"XPlat Code Coverage" --settings coverlet.runsettings
```

### Test Summary

| Type | Count | Description |
|------|-------|-------------|
| **Unit Tests** | 90 | Domain entities, handlers, validators |
| **Integration Tests** | 7 | API endpoints |
| **Total** | 97 | All passing ✅ |

### Coverage

- **Line Coverage**: ~90%
- **Method Coverage**: ~90%

---

## Test Data

The application uses **fixed seed IDs** for deterministic testing:

### Locations

| Name | ID |
|------|-----|
| JFK Airport | `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` |
| LaGuardia Airport | `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb` |
| Manhattan Downtown | `cccccccc-cccc-cccc-cccc-cccccccccccc` |
| LAX Airport | `dddddddd-dddd-dddd-dddd-dddddddddddd` |
| Hollywood | `eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee` |
| Miami Airport | `ffffffff-ffff-ffff-ffff-ffffffffffff` |
| South Beach | `00000000-0000-0000-0001-000000000001` |

### Vehicles

| License Plate | Type | Location | ID |
|--------------|------|----------|-----|
| ABC123 | Economy | JFK Airport | `20000000-0000-0000-0000-000000000001` |
| DEF456 | Compact | LaGuardia | `20000000-0000-0000-0000-000000000002` |
| GHI789 | Intermediate | Manhattan | `20000000-0000-0000-0000-000000000003` |
| JKL012 | Standard | LAX | `20000000-0000-0000-0000-000000000004` |
| MNO345 | Full Size | Hollywood | `20000000-0000-0000-0000-000000000005` |
| PQR678 | Premium | Miami Airport | `20000000-0000-0000-0000-000000000006` |
| STU901 | Luxury | South Beach | `20000000-0000-0000-0000-000000000007` |
| VWX234 | SUV | JFK Airport | `20000000-0000-0000-0000-000000000008` |
| YZA567 | Minivan | LAX | `20000000-0000-0000-0000-000000000009` |
| BCD890 | Convertible | Miami Airport | `20000000-0000-0000-0000-000000000010` |

### Vehicle Types

| Name | Category | Price/Day | ID |
|------|----------|-----------|-----|
| Economy | Economy | $29.99 | `10000000-0000-0000-0000-000000000001` |
| Compact | Economy | $34.99 | `10000000-0000-0000-0000-000000000002` |
| Intermediate | Standard | $39.99 | `10000000-0000-0000-0000-000000000003` |
| Standard | Standard | $44.99 | `10000000-0000-0000-0000-000000000004` |
| Full Size | Standard | $49.99 | `10000000-0000-0000-0000-000000000005` |
| Premium | Premium | $59.99 | `10000000-0000-0000-0000-000000000006` |
| Luxury | Premium | $79.99 | `10000000-0000-0000-0000-000000000007` |
| SUV | SUV | $69.99 | `10000000-0000-0000-0000-000000000008` |
| Minivan | Van | $64.99 | `10000000-0000-0000-0000-000000000009` |
| Convertible | Specialty | $89.99 | `10000000-0000-0000-0000-000000000010` |

---

## Business Rules

### 1. Availability by Location
- A vehicle must be available at the **pickup location**
- The return location can be different

### 2. Availability by Market
- Only vehicles **enabled for the market** (country) of the location are returned
- All seeded vehicles are enabled for the US market

### 3. Date Range Validation
- A vehicle is **not available** if there's an active reservation overlapping with the requested dates
- Minimum rental: 1 hour
- Maximum rental: 30 days

### 4. Vehicle Status
- Only vehicles with status **Available** are returned in search results

### 5. Domain Events
- When a reservation is created, a `VehicleReservedEvent` is generated
- The event is handled in-memory via MediatR

---

## Project Structure

```
OutletRentalCars/
├── OutletRentalCars.API/
│   ├── Controllers/
│   │   ├── VehiclesController.cs
│   │   └── ReservationsController.cs
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs
│   └── Program.cs
│
├── OutletRentalCars.Application/
│   ├── Commands/
│   │   └── CreateReservation/
│   ├── Queries/
│   │   ├── SearchVehicles/
│   │   └── GetReservation/
│   ├── DTOs/
│   └── Validators/
│
├── OutletRentalCars.Domain/
│   ├── Entities/
│   │   ├── Vehicle.cs
│   │   ├── Reservation.cs
│   │   ├── Location.cs
│   │   ├── Market.cs
│   │   └── VehicleType.cs
│   ├── ValueObjects/
│   │   ├── DateRange.cs
│   │   └── Coordinates.cs
│   ├── Events/
│   │   ├── VehicleEvents.cs
│   │   └── ReservationEvents.cs
│   ├── Enums/
│   └── Interfaces/
│
├── OutletRentalCars.Infrastructure/
│   ├── Persistence/
│   │   ├── MySQL/
│   │   │   ├── Configurations/
│   │   │   ├── Migrations/
│   │   │   └── Repositories/
│   │   └── MongoDB/
│   │       ├── Configurations/
│   │       └── Repositories/
│   └── Seeding/
│       ├── SeedIds.cs
│       ├── MongoDbSeeder.cs
│       └── MySqlSeeder.cs
│
├── OutletRentalCars.Framework/
│   ├── CQRS/
│   └── Events/
│
├── OutletRentalCars.UnitTests/
│   ├── Application/
│   │   ├── Commands/
│   │   ├── Queries/
│   │   └── Validators/
│   └── Domain/
│       ├── Entities/
│       └── ValueObjects/
│
├── OutletRentalCars.IntegrationTests/
│   ├── CustomWebApplicationFactory.cs
│   ├── VehiclesControllerTests.cs
│   └── ReservationsControllerTests.cs
│
├── docker-compose.yml
└── README.md
```

---

## Quick Start Commands

```bash
# Clone and navigate
git clone https://github.com/YOUR_USERNAME/OutletRentalCars.git
cd OutletRentalCars

# Start databases
docker-compose up -d

# Run application
cd OutletRentalCars.API
dotnet run

# Run tests
dotnet test

# Stop databases
docker-compose down -v
```

---

## Technologies

- .NET 8.0
- Entity Framework Core 8.0
- MongoDB.Driver
- MediatR
- FluentValidation
- xUnit
- Moq
- FluentAssertions
- Docker

---

## Author

Developed as part of the **Outlet Rental Cars Technical Test** for Browser Travel Solutions.
