# Products API

A production-quality RESTful API built with .NET 8 for managing Products and Inventory Items, featuring JWT authentication, clean architecture, and full CRUD operations.

## Overview

This API implements Clean Architecture (Domain, Application, Infrastructure, API layers) with:
- JWT Bearer authentication with refresh token support
- Full CRUD for Products and Items
- Pagination support
- FluentValidation request validation
- Serilog structured logging
- Swagger/OpenAPI documentation with API versioning
- Docker support with SQL Server

## Prerequisites

- .NET 8 SDK
- Docker Desktop (for containerized setup)
- SQL Server 2022 (for local setup)

## Solution Structure

```
ProductsAPI/
├── src/
│   ├── ProductsAPI.API/              # Web API layer: controllers, middleware, filters
│   ├── ProductsAPI.Application/      # Business logic: services, DTOs, interfaces, validators
│   ├── ProductsAPI.Domain/           # Domain entities, exceptions, events, enums
│   └── ProductsAPI.Infrastructure/   # EF Core DbContext, repositories, JWT token service
├── tests/
│   ├── ProductsAPI.API.Tests/        # Controller unit tests
│   ├── ProductsAPI.Application.Tests/# Service unit tests
│   └── ProductsAPI.Infrastructure.Tests/ # Repository integration tests (InMemory)
├── docker-compose.yml
└── ProductsAPI.sln
```

## Setup Instructions

### Option 1: Docker (Recommended)

```bash
docker-compose up --build
```

The API will be available at `http://localhost:5000`.
SQL Server runs on port `1433`.

### Option 2: Local Setup

1. Ensure SQL Server is running locally on port 1433
2. Update the connection string in `src/ProductsAPI.API/appsettings.json`
3. Run EF Core migrations:
   ```bash
   cd src/ProductsAPI.API
   dotnet ef database update --project ../ProductsAPI.Infrastructure
   ```
4. Run the API:
   ```bash
   dotnet run --project src/ProductsAPI.API
   ```
5. Open Swagger UI at `https://localhost:{port}/swagger`

## Database Schema

```sql
CREATE TABLE [dbo].[Product] (
    [Id]          INT           NOT NULL PRIMARY KEY IDENTITY (1,1),
    [ProductName] NVARCHAR(255) NOT NULL,
    [CreatedBy]   NVARCHAR(100) NOT NULL,
    [CreatedOn]   DATETIME      NOT NULL,
    [ModifiedBy]  NVARCHAR(100) NULL,
    [ModifiedOn]  DATETIME      NULL
)

CREATE TABLE [dbo].[Item] (
    [Id]        INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [ProductId] INT NOT NULL FOREIGN KEY REFERENCES Product(Id),
    [Quantity]  INT NOT NULL
)
```

## API Endpoints

### Authentication (no JWT required)

| Method | Endpoint                        | Description               |
|--------|---------------------------------|---------------------------|
| POST   | /api/v1/auth/register           | Register a new user       |
| POST   | /api/v1/auth/login              | Login, receive JWT tokens |
| POST   | /api/v1/auth/refresh            | Refresh access token      |
| POST   | /api/v1/auth/revoke             | Revoke refresh token      |

### Products (JWT required)

| Method | Endpoint                        | Description                        | Role Required |
|--------|---------------------------------|------------------------------------|---------------|
| GET    | /api/v1/products                | Get all products (paginated)       | Any           |
| GET    | /api/v1/products/{id}           | Get product by ID                  | Any           |
| POST   | /api/v1/products                | Create new product                 | Any           |
| PUT    | /api/v1/products/{id}           | Update product                     | Any           |
| DELETE | /api/v1/products/{id}           | Delete product                     | Admin only    |

### Items (JWT required)

| Method | Endpoint                                        | Description              |
|--------|-------------------------------------------------|--------------------------|
| GET    | /api/v1/products/{productId}/items              | Get all items for product|
| GET    | /api/v1/products/{productId}/items/{id}         | Get item by ID           |
| POST   | /api/v1/products/{productId}/items              | Create item for product  |
| PUT    | /api/v1/products/{productId}/items/{id}         | Update item quantity     |
| DELETE | /api/v1/products/{productId}/items/{id}         | Delete item              |

## Authentication Flow

1. **Register**: POST `/api/v1/auth/register` with `{ username, email, password }`
2. **Login**: POST `/api/v1/auth/login` with `{ email, password }` — returns `accessToken` and `refreshToken`
3. **Use API**: Include `Authorization: Bearer {accessToken}` header on all protected endpoints
4. **Refresh**: When access token expires (1 hour), POST `/api/v1/auth/refresh` with `{ refreshToken }` to get new tokens
5. **Revoke**: POST `/api/v1/auth/revoke` with `{ refreshToken }` to invalidate the refresh token

## Architecture Description

```
HTTP Request
    |
    v
[ErrorHandlingMiddleware] -> catches all exceptions, maps to HTTP status codes
    |
    v
[ValidationFilter] -> FluentValidation; returns 400 on invalid input
    |
    v
[ProductsController / ItemsController / AuthController]
    |
    v
[IProductService / IItemService / IAuthService] (Application layer)
    |
    v
[IUnitOfWork] -> coordinates repositories and commits
    |
    v
[ProductRepository / ItemRepository / UserRepository] (Infrastructure)
    |
    v
[ApplicationDbContext] (Entity Framework Core -> SQL Server)
```

**Key patterns used:**
- Repository pattern with Unit of Work
- Clean Architecture / Onion Architecture
- Dependency Injection throughout
- Record types for immutable DTOs
- AutoMapper for entity-to-DTO mapping
- JWT + Refresh Token authentication

## Running Tests

```bash
dotnet test
```

All 16 unit and integration tests should pass.

## Configuration

Key settings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ProductsDB;..."
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "ProductsAPI",
    "Audience": "ProductsAPIClients"
  }
}
```

> **Important**: Change the JWT Key to a strong secret before deploying to production.
