# Outlet Rental Cars API

API para búsqueda y reserva de vehículos construida con .NET 8 y Clean Architecture.

## Tecnologías

- .NET 8.0 / C# 12
- MySQL (datos transaccionales)
- MongoDB (catálogos)
- MediatR (CQRS)
- FluentValidation
- xUnit + FluentAssertions

## Requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

## Iniciar el Proyecto

```bash
# 1. Clonar repositorio
git clone https://github.com/YOUR_USERNAME/OutletRentalCars.git
cd OutletRentalCars

# 2. Iniciar bases de datos
docker-compose up -d

# 3. Ejecutar aplicación
cd OutletRentalCars.API
dotnet run
```

**Swagger UI**: https://localhost:7033/swagger

## Endpoints

### Buscar Vehículos
**POST** `/api/vehicles/search`
```json
{
  "pickupLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "returnLocationId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
  "pickupDate": "2026-02-05T10:00:00Z",
  "returnDate": "2026-02-08T10:00:00Z"
}
```

### Crear Reserva
**POST** `/api/reservations`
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

### Obtener Reserva
**GET** `/api/reservations/{id}`

## Datos de Prueba

### Locations
| Nombre | ID |
|--------|-----|
| JFK Airport | `aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa` |
| LaGuardia Airport | `bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb` |
| LAX Airport | `dddddddd-dddd-dddd-dddd-dddddddddddd` |
| Miami Airport | `ffffffff-ffff-ffff-ffff-ffffffffffff` |

### Vehicles
| Placa | Tipo | Location | ID |
|-------|------|----------|-----|
| ABC123 | Economy | JFK | `20000000-0000-0000-0000-000000000001` |
| VWX234 | SUV | JFK | `20000000-0000-0000-0000-000000000008` |
| JKL012 | Standard | LAX | `20000000-0000-0000-0000-000000000004` |
| PQR678 | Premium | Miami | `20000000-0000-0000-0000-000000000006` |

## Ejecutar Tests

```bash
dotnet test
```

**Resultado**: 97 tests (90 unitarios + 7 integración)

## Arquitectura

```
API → Application → Domain ← Infrastructure
```

- **Domain**: Entidades, Value Objects, Eventos
- **Application**: Commands, Queries, Validators
- **Infrastructure**: Repositorios, EF Core, MongoDB
- **API**: Controllers, Middleware

## Reglas de Negocio

1. Vehículo debe estar en la localidad de recogida
2. Solo vehículos habilitados para el mercado del país
3. Sin reservas activas en el rango de fechas
4. Solo vehículos con estado "Disponible"
