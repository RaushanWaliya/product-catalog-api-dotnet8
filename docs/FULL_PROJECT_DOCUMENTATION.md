# Product Catalog API - Full Project Documentation

This document explains the complete `UI Test` project from scratch to end. It is written for assessment review, local setup, development, testing, Docker execution, and GitHub submission.

## 1. Project Overview

The project is a RESTful backend API solution for managing Products and related Items.

The API supports:

- Product CRUD operations
- Related Item records for each Product
- JWT authentication
- Refresh-token rotation
- Role-based authorization
- SQL Server persistence with Entity Framework Core
- Request validation using FluentValidation
- Centralized error handling
- Swagger/OpenAPI documentation
- Docker and Docker Compose execution
- Unit and integration testing

Repository name:

```text
product-catalog-api-dotnet8
```

GitHub repository:

```text
https://github.com/RaushanWaliya/product-catalog-api-dotnet8
```

## 2. Technology Stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | .NET 8 |
| API Framework | ASP.NET Core Web API |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT Bearer Token |
| Refresh Tokens | Stored hashed in database |
| Validation | FluentValidation |
| Logging | Serilog |
| Documentation | Swagger/OpenAPI |
| Testing | xUnit, Moq, WebApplicationFactory |
| Containerization | Docker, Docker Compose |
| Architecture | Clean Architecture style |

## 3. Folder Structure

```text
UI Test/
├── database/
│   └── schema.sql
├── docs/
│   └── FULL_PROJECT_DOCUMENTATION.md
├── src/
│   ├── ProductCatalog.Api/
│   ├── ProductCatalog.Application/
│   ├── ProductCatalog.Domain/
│   └── ProductCatalog.Infrastructure/
├── tests/
│   ├── ProductCatalog.Api.Tests/
│   └── ProductCatalog.Application.Tests/
├── docker-compose.yml
├── global.json
├── ProductCatalog.sln
├── README.md
├── .gitignore
└── .dockerignore
```

## 4. Layer-Wise Explanation

### 4.1 ProductCatalog.Domain

Path:

```text
src/ProductCatalog.Domain
```

Purpose:

- Contains core business entities.
- Does not depend on API, infrastructure, or database implementation.
- Keeps the domain model clean and reusable.

Important folders:

```text
Entities/
Exceptions/
```

Important files:

| File | Purpose |
|---|---|
| `AuditableEntity.cs` | Base entity with `Id`, `CreatedBy`, `CreatedOn`, `ModifiedBy`, `ModifiedOn` |
| `Product.cs` | Product domain entity |
| `Item.cs` | Related item entity with quantity |
| `RefreshToken.cs` | Refresh token persistence entity |
| `NotFoundException.cs` | Domain exception for missing resources |
| `ConflictException.cs` | Domain exception for duplicate/conflicting records |
| `UnauthorizedDomainException.cs` | Domain exception for auth failures |

### 4.2 ProductCatalog.Application

Path:

```text
src/ProductCatalog.Application
```

Purpose:

- Contains application logic.
- Defines service interfaces.
- Defines DTOs.
- Handles validation rules.
- Coordinates repositories and unit of work.

Important folders:

```text
DTOs/
Interfaces/
Services/
Validators/
```

Important responsibilities:

- Product service logic
- Auth service logic
- DTO definitions
- Validation rules
- Repository abstractions

Important files:

| File | Purpose |
|---|---|
| `ProductService.cs` | Product CRUD business workflow |
| `AuthService.cs` | Login, refresh, revoke workflow |
| `CreateProductRequestValidator.cs` | Validation for create product request |
| `UpdateProductRequestValidator.cs` | Validation for update product request |
| `AuthRequestValidators.cs` | Login and refresh token validation |
| `IProductRepository.cs` | Product repository contract |
| `IProductService.cs` | Product service contract |
| `IAuthService.cs` | Auth service contract |
| `ITokenService.cs` | JWT/refresh-token service contract |
| `IUnitOfWork.cs` | Transaction save abstraction |

### 4.3 ProductCatalog.Infrastructure

Path:

```text
src/ProductCatalog.Infrastructure
```

Purpose:

- Handles external implementation details.
- Contains EF Core DbContext.
- Contains repository implementations.
- Contains JWT token generation implementation.
- Contains current-user resolution.

Important folders:

```text
Data/
Identity/
Services/
```

Important files:

| File | Purpose |
|---|---|
| `ApplicationDbContext.cs` | EF Core database context |
| `ProductConfiguration.cs` | Product table mapping |
| `ItemConfiguration.cs` | Item table mapping |
| `RefreshTokenConfiguration.cs` | Refresh token table mapping |
| `ProductRepository.cs` | Product repository implementation |
| `RefreshTokenRepository.cs` | Refresh token repository implementation |
| `UnitOfWork.cs` | EF Core save abstraction |
| `JwtTokenService.cs` | Creates JWT and refresh tokens |
| `JwtOptions.cs` | JWT configuration model |
| `CurrentUserService.cs` | Reads username from authenticated request |

### 4.4 ProductCatalog.Api

Path:

```text
src/ProductCatalog.Api
```

Purpose:

- Exposes HTTP endpoints.
- Configures middleware.
- Configures authentication and authorization.
- Configures Swagger.
- Configures versioning.
- Handles global API pipeline.

Important folders:

```text
Controllers/
Extensions/
Middleware/
Properties/
```

Important files:

| File | Purpose |
|---|---|
| `Program.cs` | Application startup and middleware pipeline |
| `ProductsController.cs` | Product API endpoints |
| `AuthController.cs` | Login, refresh, revoke endpoints |
| `ApiServiceCollectionExtensions.cs` | API service registration |
| `DatabaseInitializationExtensions.cs` | Development database auto-create logic |
| `ErrorHandlingMiddleware.cs` | Centralized exception handling |
| `SecurityHeadersMiddleware.cs` | Adds security headers |
| `appsettings.json` | Main configuration |
| `Dockerfile` | API container build instructions |

### 4.5 Tests

Path:

```text
tests
```

Projects:

| Project | Purpose |
|---|---|
| `ProductCatalog.Application.Tests` | Unit tests for application services |
| `ProductCatalog.Api.Tests` | Integration tests for API endpoints |

Important files:

| File | Purpose |
|---|---|
| `ProductServiceTests.cs` | Tests product service create/conflict/not-found cases |
| `AuthAndProductsTests.cs` | Tests API auth and product create/read flow |

## 5. Database Design

The assessment requested `Product` and `Item` tables.

### Product Table

```sql
CREATE TABLE [dbo].[Product]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [ProductName] NVARCHAR(255) NOT NULL,
    [CreatedBy] NVARCHAR(100) NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [ModifiedBy] NVARCHAR(100) NULL,
    [ModifiedOn] DATETIME2 NULL
);
```

### Item Table

```sql
CREATE TABLE [dbo].[Item]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [FK_Item_Product_ProductId]
        FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Product]([Id])
        ON DELETE CASCADE
);
```

### RefreshToken Table

Refresh tokens were added to support secure authentication.

```sql
CREATE TABLE [dbo].[RefreshToken]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [UserName] NVARCHAR(100) NOT NULL,
    [TokenHash] NVARCHAR(128) NOT NULL,
    [ExpiresOn] DATETIME2 NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [RevokedOn] DATETIME2 NULL,
    [ReplacedByTokenHash] NVARCHAR(128) NULL
);
```

Full SQL script:

```text
database/schema.sql
```

## 6. API Endpoints

Base URL when running with Docker:

```text
http://localhost:8080
```

Swagger:

```text
http://localhost:8080/swagger
```

Health check:

```text
GET /health
```

### Auth Endpoints

| Method | Endpoint | Auth Required | Purpose |
|---|---|---|---|
| POST | `/api/v1/auth/login` | No | Login and get access/refresh token |
| POST | `/api/v1/auth/refresh` | No | Rotate refresh token and get new access token |
| POST | `/api/v1/auth/revoke` | Yes | Revoke refresh token |

### Product Endpoints

| Method | Endpoint | Auth Required | Role | Purpose |
|---|---|---|---|---|
| GET | `/api/v1/products` | Yes | Any authenticated user | Get paged products |
| GET | `/api/v1/products/{id}` | Yes | Any authenticated user | Get product by id |
| GET | `/api/v1/products/{id}/items` | Yes | Any authenticated user | Get product items |
| POST | `/api/v1/products` | Yes | Admin/ProductManager | Create product |
| PUT | `/api/v1/products/{id}` | Yes | Admin/ProductManager | Update product |
| DELETE | `/api/v1/products/{id}` | Yes | Admin/ProductManager | Delete product |

## 7. Authentication Flow

Demo users are configured in:

```text
src/ProductCatalog.Api/appsettings.json
```

Admin user:

```json
{
  "userName": "admin",
  "password": "Admin@12345"
}
```

Reader user:

```json
{
  "userName": "reader",
  "password": "Reader@12345"
}
```

### Step 1: Login

Endpoint:

```text
POST /api/v1/auth/login
```

Request:

```json
{
  "userName": "admin",
  "password": "Admin@12345"
}
```

Response:

```json
{
  "accessToken": "...",
  "refreshToken": "...",
  "accessTokenExpiresOn": "...",
  "refreshTokenExpiresOn": "..."
}
```

### Step 2: Authorize in Swagger

Click `Authorize` and paste:

```text
Bearer YOUR_ACCESS_TOKEN
```

### Step 3: Call Product APIs

Example:

```text
GET /api/v1/products
```

## 8. Product CRUD Examples

### Create Product

```http
POST /api/v1/products
Authorization: Bearer YOUR_ACCESS_TOKEN
Content-Type: application/json
```

```json
{
  "productName": "Keyboard",
  "items": [
    {
      "quantity": 10
    }
  ]
}
```

### Get Products

```http
GET /api/v1/products?pageNumber=1&pageSize=20
Authorization: Bearer YOUR_ACCESS_TOKEN
```

### Get Product By Id

```http
GET /api/v1/products/1
Authorization: Bearer YOUR_ACCESS_TOKEN
```

### Update Product

```http
PUT /api/v1/products/1
Authorization: Bearer YOUR_ACCESS_TOKEN
Content-Type: application/json
```

```json
{
  "productName": "Mechanical Keyboard",
  "items": [
    {
      "quantity": 15
    }
  ]
}
```

### Delete Product

```http
DELETE /api/v1/products/1
Authorization: Bearer YOUR_ACCESS_TOKEN
```

## 9. Local Setup From Scratch

### Prerequisites

Install:

- .NET 8 SDK
- Docker Desktop
- Git

Check versions:

```powershell
dotnet --version
docker --version
docker compose version
git --version
```

### Clone Repository

```powershell
git clone https://github.com/RaushanWaliya/product-catalog-api-dotnet8.git
cd product-catalog-api-dotnet8
```

### Restore Packages

```powershell
dotnet restore
```

### Build

```powershell
dotnet build ProductCatalog.sln
```

### Run Tests

```powershell
dotnet test ProductCatalog.sln
```

## 10. Running With Docker Compose

From the root folder:

```powershell
docker compose up --build
```

This starts:

- API container
- SQL Server container
- SQL Server volume

Open Swagger:

```text
http://localhost:8080/swagger
```

Health check:

```text
http://localhost:8080/health
```

Stop containers:

```powershell
docker compose down
```

Stop and remove database volume:

```powershell
docker compose down -v
```

## 11. Running Without Docker

Start SQL Server locally and update:

```text
src/ProductCatalog.Api/appsettings.Development.json
```

### Option A: Windows Authentication

Use this when SQL Server is installed on the same Windows machine and your Windows user has access to SQL Server.

Connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProductCatalogDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Verify SQL Server with Windows Authentication:

```powershell
sqlcmd -S localhost -E -Q "SELECT @@SERVERNAME AS ServerName, SYSTEM_USER AS LoginName;"
```

Create database manually if needed:

```powershell
sqlcmd -S localhost -E -Q "IF DB_ID('ProductCatalogDb') IS NULL CREATE DATABASE ProductCatalogDb;"
```

### Option B: SQL Authentication

Use this when connecting through a SQL login such as `sa`.

Connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ProductCatalogDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True"
  }
}
```

Run API:

```powershell
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

Then open the Swagger URL shown in the terminal.

Example local Swagger URL:

```text
http://localhost:5293/swagger
```

Test login:

```json
{
  "userName": "admin",
  "password": "Admin@12345"
}
```

## 12. Development Database Initialization

For development environment, the API automatically creates the database schema using:

```text
src/ProductCatalog.Api/Extensions/DatabaseInitializationExtensions.cs
```

This helps Docker Compose run cleanly without manually creating tables.

For production, prefer EF Core migrations:

```powershell
dotnet ef migrations add InitialCreate --project src/ProductCatalog.Infrastructure --startup-project src/ProductCatalog.Api
dotnet ef database update --project src/ProductCatalog.Infrastructure --startup-project src/ProductCatalog.Api
```

## 13. Validation Rules

Product validation:

- `ProductName` is required.
- `ProductName` maximum length is 255.
- Item quantity must be greater than 0.

Auth validation:

- `UserName` is required.
- `Password` is required.
- `RefreshToken` is required.

Validation files:

```text
src/ProductCatalog.Application/Validators
```

## 14. Error Handling

Central middleware:

```text
src/ProductCatalog.Api/Middleware/ErrorHandlingMiddleware.cs
```

It handles:

- Validation errors: `400 Bad Request`
- Not found errors: `404 Not Found`
- Conflict errors: `409 Conflict`
- Unauthorized domain errors: `401 Unauthorized`
- Unexpected errors: `500 Internal Server Error`

Responses use a consistent problem-style JSON format.

## 15. Security Measures

Implemented security features:

- JWT access tokens
- Refresh token hashing
- Refresh token rotation
- Role-based authorization
- Input validation
- CORS policy
- HTTPS redirection
- Security headers
- Centralized error handling

Security headers are added in:

```text
src/ProductCatalog.Api/Middleware/SecurityHeadersMiddleware.cs
```

## 16. Performance Considerations

Implemented:

- Async/await across services and repositories
- Pagination for product listing
- `AsNoTracking()` for read-only queries
- SQL indexes
- Response compression

Indexes:

- Unique index on `Product.ProductName`
- Index on `Item.ProductId`
- Unique index on `RefreshToken.TokenHash`

## 17. Testing Strategy

### Unit Tests

Project:

```text
tests/ProductCatalog.Application.Tests
```

Covers:

- Product creation
- Duplicate product conflict
- Missing product not-found behavior

### Integration Tests

Project:

```text
tests/ProductCatalog.Api.Tests
```

Covers:

- Unauthorized access
- Login
- Create product
- Read product

Run all tests:

```powershell
dotnet test ProductCatalog.sln
```

## 18. Docker Details

### Dockerfile

Path:

```text
src/ProductCatalog.Api/Dockerfile
```

Purpose:

- Builds API using .NET SDK image.
- Publishes API.
- Runs API using ASP.NET runtime image.

### Docker Compose

Path:

```text
docker-compose.yml
```

Services:

| Service | Purpose |
|---|---|
| `api` | Runs ASP.NET Core API |
| `sqlserver` | Runs SQL Server 2022 |

Ports:

| Service | Port |
|---|---|
| API | `8080:8080` |
| SQL Server | `11433:1433` |

Docker SQL Server is exposed on host port `11433` so it can run independently beside a locally installed SQL Server that may already use `1433`.

### Running Local SQL Server and Docker SQL Server Independently

This solution supports two separate run modes.

| Mode | API URL | Database Connection |
|---|---|---|
| Local API + Local SQL Server | `http://localhost:5293/swagger` | `Server=localhost;Database=ProductCatalogDb;Trusted_Connection=True;TrustServerCertificate=True` |
| Docker API + Docker SQL Server | `http://localhost:8080/swagger` | `Server=sqlserver,1433;Database=ProductCatalogDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True` |

The Docker SQL Server container is also available from the host machine at:

```text
localhost,11433
```

Use these credentials from SSMS or `sqlcmd`:

```text
User Id: sa
Password: Your_password123
```

Local SQL Server Windows Authentication check:

```powershell
sqlcmd -S localhost -E -Q "SELECT @@SERVERNAME AS ServerName, SYSTEM_USER AS LoginName;"
```

Docker SQL Server check:

```powershell
sqlcmd -S localhost,11433 -U sa -P "Your_password123" -Q "SELECT @@SERVERNAME AS ServerName, SYSTEM_USER AS LoginName;"
```

Run local mode:

```powershell
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

Run Docker mode:

```powershell
docker compose up --build
```

Stop Docker mode:

```powershell
docker compose down
```

## 19. GitHub Submission Process

Local repository was initialized with:

```powershell
git init -b main
git add .
git commit -m "Initial Product Catalog API assessment solution"
```

Remote:

```powershell
git remote add origin https://github.com/RaushanWaliya/product-catalog-api-dotnet8.git
git push -u origin main
```

Final repository:

```text
https://github.com/RaushanWaliya/product-catalog-api-dotnet8
```

## 20. Assessment Email

Subject line:

```text
CRN Technical Assessment Complete Successfully
```

Email body:

```text
Hello,

I have completed the technical assessment. Please find the public GitHub repository link below:

https://github.com/RaushanWaliya/product-catalog-api-dotnet8

Regards,
Raushan Raj
```

## 21. Important Commands Summary

Build:

```powershell
dotnet build ProductCatalog.sln
```

Test:

```powershell
dotnet test ProductCatalog.sln
```

Run with Docker:

```powershell
docker compose up --build
```

Stop Docker:

```powershell
docker compose down
```

Open Swagger:

```text
http://localhost:8080/swagger
```

Push changes:

```powershell
git add .
git commit -m "Update documentation"
git push
```

## 22. End-to-End Run Checklist

1. Start Docker Desktop.
2. Open terminal in project root.
3. Run:

```powershell
docker compose up --build
```

4. Open:

```text
http://localhost:8080/swagger
```

5. Login with admin:

```json
{
  "userName": "admin",
  "password": "Admin@12345"
}
```

6. Copy `accessToken`.
7. Click Swagger `Authorize`.
8. Paste:

```text
Bearer YOUR_ACCESS_TOKEN
```

9. Test product endpoints.
10. Stop containers:

```powershell
docker compose down
```

## 23. Final Review

This project satisfies the assessment expectations:

- RESTful Products CRUD API
- Product and Item database structure
- Clean architecture
- SQL Server with EF Core
- Authentication and authorization
- Refresh token strategy
- Validation
- Error handling middleware
- Swagger documentation
- Docker and Docker Compose setup
- Unit and integration tests
- Deployment and setup documentation
