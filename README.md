# Product Catalog REST API

RESTful backend API for Products CRUD using .NET 8, ASP.NET Core Web API, SQL Server, Entity Framework Core, JWT authentication with refresh-token rotation, FluentValidation, Swagger/OpenAPI, Serilog, Docker, and xUnit tests.

## Architecture

- `ProductCatalog.Api`: controllers, middleware, API versioning, Swagger, authentication, security headers.
- `ProductCatalog.Application`: DTOs, interfaces, validation, product/auth services.
- `ProductCatalog.Domain`: entities and domain exceptions.
- `ProductCatalog.Infrastructure`: EF Core `ApplicationDbContext`, repository pattern, unit of work, JWT token generation, current-user service.
- `tests`: application unit tests and API integration test scaffolding.

For complete from-scratch setup, folder-wise explanation, API examples, Docker flow, testing, GitHub submission, and assessment notes, see:

```text
docs/FULL_PROJECT_DOCUMENTATION.md
```

## Main Endpoints

- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/revoke`
- `GET /api/v1/products?pageNumber=1&pageSize=20&search=reader`
- `GET /api/v1/products/{id}`
- `GET /api/v1/products/{id}/items`
- `POST /api/v1/products`
- `PUT /api/v1/products/{id}`
- `DELETE /api/v1/products/{id}`
- `GET /health`

## Authentication Flow

1. Call `POST /api/v1/auth/login` with one of the demo users.
2. Use the returned access token as `Authorization: Bearer <token>`.
3. Use the refresh token at `POST /api/v1/auth/refresh` when the access token expires.
4. Refresh tokens are stored hashed and rotated on refresh.

Demo users:

```json
{ "userName": "admin", "password": "Admin@12345" }
{ "userName": "reader", "password": "Reader@12345" }
```

`reader` can read products. `admin` can create, update, and delete products.

## Local Setup

Install the .NET 8 SDK and Docker Desktop.

```bash
dotnet restore
dotnet build
dotnet test
docker compose up --build
```

Swagger runs at:

```text
http://localhost:8080/swagger
```

## Run With Local SQL Server and Windows Authentication

If SQL Server is installed on your Windows system, use the development connection string:

```json
"DefaultConnection": "Server=localhost;Database=ProductCatalogDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Then run:

```powershell
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

The app will create the `ProductCatalogDb` tables automatically in Development. Open the Swagger URL shown in the terminal, for example:

```text
http://localhost:5293/swagger
```

## Run Local SQL Server and Docker SQL Server Independently

This repo supports both flows:

| Flow | API URL | SQL Server |
|---|---|---|
| Local Windows Auth | `http://localhost:5293/swagger` | Local SQL Server: `localhost` |
| Docker Compose | `http://localhost:8080/swagger` | Docker SQL Server: host port `11433`, container port `1433` |

Docker SQL Server is mapped to `localhost,11433` so it does not conflict with your local SQL Server.

Run local API with local SQL Server:

```powershell
dotnet run --project src/ProductCatalog.Api/ProductCatalog.Api.csproj
```

Run Docker API with Docker SQL Server:

```powershell
docker compose up --build
```

Optional: connect to Docker SQL Server from SSMS/sqlcmd:

```text
Server: localhost,11433
Authentication: SQL Server Authentication
User: sa
Password: Your_password123
```

## Database

The EF Core model maps to:

- `dbo.Product`
- `dbo.Item`
- `dbo.RefreshToken`

The assessment table structure is also included in `database/schema.sql`.

For a production deployment, create EF migrations with:

```bash
dotnet ef migrations add InitialCreate --project src/ProductCatalog.Infrastructure --startup-project src/ProductCatalog.Api
dotnet ef database update --project src/ProductCatalog.Infrastructure --startup-project src/ProductCatalog.Api
```

## Performance Considerations

- Async API all the way down.
- `AsNoTracking()` for read-only paged queries.
- Pagination for product collections.
- SQL indexes on product name, product item relation, and refresh token hash.
- Response compression enabled.

## Security Measures

- JWT authentication with short-lived access tokens.
- Refresh-token hashing and rotation.
- Role-based authorization for write operations.
- FluentValidation for request validation.
- CORS policy configured through settings.
- HTTPS redirection and security headers.
- Centralized error handling with consistent problem responses.

## Deployment Notes

- Configure `ConnectionStrings__DefaultConnection`.
- Configure a strong `Jwt__SigningKey` using secrets or environment variables.
- Run SQL migrations during release.
- Keep Swagger enabled only in non-production environments unless protected.
