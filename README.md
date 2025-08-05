# Order Processing Service

A .NET 9 microservice for order processing using Domain-Driven Design (DDD).

## Architecture

This project follows Clean Architecture and Domain-Driven Design principles with the following layers:

- **Domain Layer**: Contains the `Order` aggregate and Value Objects (`ProductDetails`, `InvoiceAddress`, etc.). Enforces business rules (e.g., valid email, positive product amount).
- **Application Layer**: Uses MediatR for command/query handling and FluentValidation for input validation.
- **Infrastructure Layer**: Persists data to PostgreSQL using EF Core and logs events with Serilog.
- **API Layer**: Exposes REST endpoints (`POST /orders`, `GET /orders/{orderNumber}`) using ASP.NET Core.

## Data Flow Overview

1. **POST /orders**:
   - **API Layer**: Receives JSON, maps to `CreateOrderCommand`, and sends to MediatR.
   - **Application Layer**: Validates the command using FluentValidation, maps DTOs to domain objects, calls `Order.Create`, checks stock (mocked), and uses `IOrderRepository` to persist.
   - **Domain Layer**: Creates the `Order` aggregate, enforcing business rules (e.g., valid email).
   - **Infrastructure Layer**: Saves the order to PostgreSQL via EF Core.
   - **Response**: Returns `201 Created` with the `OrderNumber`.

2. **GET /orders/{orderNumber}**:
   - **API Layer**: Sends `GetOrderQuery` with the `orderNumber` to MediatR.
   - **Application Layer**: Calls `IOrderRepository.GetByOrderNumberAsync` and maps the result to `OrderDto`.
   - **Infrastructure Layer**: Retrieves the order from PostgreSQL.
   - **Response**: Returns `200 OK` with the order details or `404 Not Found`.

3. **Logging**: Serilog logs events (e.g., order creation) and errors to a file (`logs/log-.txt`).

4. **Error Handling**: Validation errors (e.g., invalid email) return `400 Bad Request`. Unexpected errors return `500 Internal Server Error` via the `ExceptionMiddleware`.



##  API Demo Screenshots

### ✅ Create Order (POST /orders)

![POST /orders response](outputSS/post.png)

---

###  Get Order (GET /orders/{orderNumber})

![GET /orders/{orderNumber} response](outputSS/get.png)

## Setup

### Prerequisites
- .NET 9 SDK
- PostgreSQL (or use Docker: `docker-compose up -d`)

### Running the Service

1. **Start the database**:
   ```bash
   docker-compose up -d
   ```

2. **Restore and build the project**:
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Run the service**:
   ```bash
   cd src/OrderProcessingService.Api
   dotnet run
   ```

4. **Access Swagger**:
   - Open `http://localhost:5000/swagger` in a browser.

## API Endpoints

### POST /orders
Creates a new order.

**Request Body**:
```json
{
  "products": [
    {
      "productId": "12345",
      "productName": "Gaming Laptop",
      "productAmount": 2,
      "productPrice": 1499.99
    }
  ],
  "invoiceAddress": "123 Sample Street, 90402 Berlin",
  "invoiceEmailAddress": "customer@example.com",
  "invoiceCreditCardNumber": "1234-5678-9101-1121"
}
```

**Response**:
- `201 Created` with `OrderNumber` if successful
- `400 Bad Request` if validation fails

### GET /orders/{orderNumber}
Retrieves an order by order number.

**Response**:
- `200 OK` with order details if found
- `404 Not Found` if order doesn't exist

## Running Tests

```bash
cd src/OrderProcessingService.Tests
dotnet test
```

## Project Structure

```
OrderProcessingService/
├── src/
│   ├── OrderProcessingService.Domain/          # Domain layer (entities, value objects)
│   ├── OrderProcessingService.Application/     # Application layer (commands, queries, validators)
│   ├── OrderProcessingService.Infrastructure/ # Infrastructure layer (database, logging)
│   ├── OrderProcessingService.Api/            # API layer (controllers, middleware)
│   └── OrderProcessingService.Tests/          # Tests (unit, integration)
├── docker-compose.yml                         # PostgreSQL database setup
└── README.md                                  # This file
```

## Key Features

- **Domain-Driven Design**: Clear separation of concerns with domain entities and value objects
- **CQRS Pattern**: Commands and queries handled by MediatR
- **Validation**: FluentValidation for input validation
- **Logging**: Serilog for structured logging
- **Database**: PostgreSQL with Entity Framework Core
- **Testing**: XUnit with Moq for unit testing
- **API Documentation**: Swagger/OpenAPI integration

## Dependencies

- ASP.NET Core 9
- Entity Framework Core 9
- MediatR 12.2.0
- FluentValidation 11.8.1
- Serilog 3.1.1
- XUnit 2.6.6
- Moq 4.20.70

## Challenges and Solutions

- **Mapping Value Objects with EF Core**: Used `OwnsMany`/`OwnsOne` for persistence
- **Stock availability**: Mocked for simplicity; real implementation would integrate with an inventory service
- **Error handling**: Global exception middleware for consistent error responses
- **Validation**: FluentValidation for comprehensive input validation

## Next Steps

- Add authentication and authorization
- Implement real inventory service integration
- Add event sourcing for audit trail
- Implement caching with Redis
- Add health checks and monitoring
- Set up CI/CD pipeline 