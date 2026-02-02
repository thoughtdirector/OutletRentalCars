# Outlet Rental Cars API

Prueba Técnica - Desarrollador .NET para **Browser Travel Solutions**

---

## Descripción de la Solución

API RESTful para el sistema de búsqueda y reserva de vehículos de [Outlet Rental Cars](https://www.outletrentalcars.com).

### Funcionalidades Implementadas

- **Búsqueda de vehículos**: Endpoint que permite buscar vehículos disponibles por localidad y rango de fechas
- **Creación de reservas**: Comando para crear reservas con validación de disponibilidad
- **Eventos de dominio**: Generación de `VehicleReservedEvent` al crear una reserva (manejado in-memory)

### Reglas de Negocio Implementadas

| Regla | Implementación |
|-------|----------------|
| Disponibilidad por Localidad | El vehículo debe estar en la localidad de recogida |
| Disponibilidad por Mercado | Solo vehículos habilitados para el país de la localidad |
| Rango de Fechas | Sin reservas activas que se crucen con las fechas solicitadas |
| Estado del Vehículo | Solo vehículos con estado "Disponible" |

---

## Decisiones Técnicas

### Arquitectura

Se implementó **Clean Architecture** con las siguientes capas:

```
OutletRentalCars.API           → Controllers, Middleware
OutletRentalCars.Application   → Commands, Queries, Validators (CQRS)
OutletRentalCars.Domain        → Entidades, Value Objects, Eventos
OutletRentalCars.Infrastructure→ Repositorios, DbContexts, Seeders
OutletRentalCars.Framework     → Interfaces base CQRS
```

### Stack Tecnológico

| Tecnología | Uso |
|------------|-----|
| **.NET 8.0** | Framework principal (superior a .NET 7 requerido) |
| **MySQL** | Datos transaccionales (Vehicles, Reservations) |
| **MongoDB** | Datos de catálogo (Markets, Locations, VehicleTypes) |
| **MediatR** | Implementación de CQRS (Commands/Queries) |
| **FluentValidation** | Validación de requests |
| **Entity Framework Core** | ORM para MySQL |
| **xUnit + Moq + FluentAssertions** | Testing |

### Patrones y Principios

- **CQRS**: Separación de Commands (escritura) y Queries (lectura)
- **Repository Pattern**: Abstracción de acceso a datos
- **Unit of Work**: Gestión de transacciones
- **Domain Events**: `VehicleReservedEvent` manejado in-memory via MediatR
- **SOLID, DRY, KISS**: Aplicados en todo el código

### Otras Decisiones

- **IDs fijos en Seed**: Permite testing determinístico con identificadores conocidos
- **Primary Constructors (C# 12)**: Inyección de dependencias más limpia
- **Value Objects**: `DateRange` y `Coordinates` para encapsular lógica de dominio

---

## Cómo Ejecutar el Proyecto

### Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Pasos

**1. Clonar el repositorio**
```bash
git clone https://github.com/thoughtdirector/OutletRentalCars.git
cd OutletRentalCars
```

**2. Iniciar las bases de datos**
```bash
docker-compose up -d
```

**3. Ejecutar la aplicación**
```bash
cd OutletRentalCars.API
dotnet run
```

**4. Acceder a Swagger**
```
https://localhost:7033/swagger
```

### Ejecutar Tests

```bash
dotnet test
```

**Resultado**: 97 tests pasando (90 unitarios + 7 integración)

---

## Probar los Endpoints

### 1. Buscar Vehículos

**POST** `https://localhost:7033/api/vehicles/search`

```json
{
  "pickupLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "returnLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "pickupDate": "2026-02-05T10:00:00Z",
  "returnDate": "2026-02-08T10:00:00Z"
}
```

### 2. Crear Reserva

**POST** `https://localhost:7033/api/reservations`

```json
{
  "vehicleId": "20000000-0000-0000-0000-000000000001",
  "pickupLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "returnLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "pickupDate": "2026-02-05T10:00:00Z",
  "returnDate": "2026-02-08T10:00:00Z",
  "customerName": "John Doe",
  "customerEmail": "john@example.com"
}
```

### 3. Obtener Reserva

**GET** `https://localhost:7033/api/reservations/{id}`

---

## Datos de Prueba (Seed)

### Locations Disponibles

| Nombre | ID |
|--------|-----|
| JFK Airport | `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` |
| LaGuardia Airport | `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb` |
| LAX Airport | `dddddddd-dddd-dddd-dddd-dddddddddddd` |
| Miami Airport | `ffffffff-ffff-ffff-ffff-ffffffffffff` |

### Vehículos Disponibles

| Placa | Tipo | Location | ID |
|-------|------|----------|-----|
| ABC123 | Economy | JFK Airport | `20000000-0000-0000-0000-000000000001` |
| VWX234 | SUV | JFK Airport | `20000000-0000-0000-0000-000000000008` |
| JKL012 | Standard | LAX Airport | `20000000-0000-0000-0000-000000000004` |
| PQR678 | Premium | Miami Airport | `20000000-0000-0000-0000-000000000006` |
