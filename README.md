# Shop Web API

A REST API for a small online shop (users, products, categories and orders), built with ASP.NET Core on **.NET 10**. It includes a static HTML/CSS/JavaScript client, served from `WebApi/wwwroot`.

## Technologies

| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core Web API (.NET 10) |
| Database | SQL Server LocalDB |
| ORM | Entity Framework Core, Database First |
| Object mapping | AutoMapper |
| Logging | NLog |
| API documentation | Swagger (OpenAPI) |
| Tests | xUnit, Moq |

## Architecture

The solution is divided into layers, each in its own project:

| Layer | Project | Responsibility |
| --- | --- | --- |
| Application | `WebApi` | Controllers, middleware, configuration and the static client files |
| Service | `Services` | Business logic |
| Repository | `Repository` | Database access through the EF `ShopContext` |
| Entities | `Entity` | Classes that represent the database tables |
| DTOs | `DTOs` | Objects the API receives and returns |

The `Tests` project contains the unit tests and the integration tests.

A request passes through the layers in this order:

```text
Client → Controller → Service → Repository → ShopContext → SQL Server
```

### Design decisions

- **Dependency Injection**: layers depend on interfaces, not on concrete classes. The implementations are registered in `WebApi/Program.cs`.
- **Database First**: the entities and `ShopContext` were generated from an existing database, so there are no EF migrations.
- **Scalability**: database access uses `async`/`await` through all the layers, so threads are not blocked while waiting for the database.
- **DTOs**: implemented as C# `record` types. They decouple the API from the entities and prevent circular references between related objects. AutoMapper converts between DTOs and entities, and the maps are in `WebApi/AutoMapping.cs`.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB, with an existing database named `Shop` on `(localdb)\MSSQLLocalDB`

The repository does not include a script that creates the database.

### Run

1. If your database is on a different server, update `ConnectionStrings:Shop` in `WebApi/appsettings.json`.
2. Update the log file paths and email settings in `WebApi/nlog.config`. The paths are absolute and specific to the original development machine.
3. If you have not used an ASP.NET Core HTTPS certificate on this machine, trust one:

   ```bash
   dotnet dev-certs https --trust
   ```

4. Start the application from the repository root:

   ```bash
   dotnet run --project WebApi --launch-profile https
   ```

| Page | URL |
| --- | --- |
| Client | https://localhost:7027/Home.html |
| Swagger UI | https://localhost:7027/swagger |

HTTP requests to http://localhost:5058 are redirected to HTTPS by `UseHttpsRedirection`.

### Test

```bash
dotnet test WebApi.slnx
```

- `Tests/UnitTests`: unit tests for the controllers, services, repositories and middleware. Everything is mocked with Moq; the repositories mock `ShopContext` with `Moq.EntityFrameworkCore`.
- `Tests/IntegrationTests`: the repositories against a real SQL Server. Each test class creates its own temporary LocalDB database (`Shop_Test_<guid>`) and deletes it at the end, so the `Shop` database is never touched. They need SQL Server LocalDB, and they are marked with `[Trait("Category", "Integration")]`, so the unit tests alone run with `dotnet test WebApi.slnx --filter "Category!=Integration"`.

## Read-only database access for Claude Code (MCP)

Claude Code can answer questions about the `Shop` database, such as "how many products are there?", through Microsoft's [Data API Builder](https://learn.microsoft.com/azure/data-api-builder/) (DAB) running as an MCP server. It can only read:

- `.claude/mcps/dab/dab-config.json` exposes the tables as entities (`Category`, `Product`, `Order`, `OrderItem`, `User`, `Rating`) and gives the `anonymous` role only the `read` action on each of them.
- The MCP write tools (`create_record`, `update_record`, `delete_record`, `execute_entity`) are turned off, so Claude Code gets only `describe_entities`, `read_records` and `aggregate_records`.
- The `Password` column of `User` is excluded and can't be read.

To use it:

1. Restore the tool once: `dotnet tool restore` (DAB 2.1.7 is pinned in `dotnet-tools.json`).
2. Open Claude Code in the project folder. It reads `.mcp.json` and asks once to approve the `shop-db` server.

The connection string is in `.mcp.json` (`DAB_CONNECTION_STRING`).

## API endpoints

All the endpoints can be viewed and tested in Swagger UI, which is available in the Development environment.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/categories` | Get all categories |
| `GET` | `/api/categories/{id}` | Get a category |
| `GET` | `/api/products` | Search products, with filters and paging |
| `GET` | `/api/products/{id}` | Get a product |
| `GET` | `/api/orders/{id}` | Get an order |
| `POST` | `/api/orders` | Create an order |
| `GET` | `/api/users/{id}` | Get a user |
| `POST` | `/api/users/signup` | Register a user |
| `POST` | `/api/users/login` | Log in |
| `PUT` | `/api/users/{id}` | Update a user |
| `POST` | `/api/password` | Get the strength score of a password |

Behavior worth knowing:

- A login with a wrong email or password returns `204 No Content`.
- Signing up or updating a user returns `400 Bad Request` if the password is too weak, and `409 Conflict` if the email is already taken.
- The product search accepts `position` (page number, from 1), `skip` (page size, up to 100), `minPrice`, `maxPrice`, `desc` and `categoryIds`. It returns `{ products, totalCount }`.

## Configuration

Settings are stored in `appsettings` files. The file for the current environment, such as `appsettings.Development.json`, overrides the values in `appsettings.json`.

| Setting | Description |
| --- | --- |
| `ConnectionStrings:Shop` | Database connection string |
| `PasswordPolicy:MinimumStrength` | Minimum accepted password strength score (default: 3) |
| `Logging:LogLevel` | Log levels |

## Error handling, logging and monitoring

- **Errors**: `ErrorHandlingMiddleware` catches unhandled exceptions, logs them and returns `500 Internal Server Error` with a general message, without exposing internal details.
- **Logging**: NLog writes logs to daily JSON files and is configured to email errors. The settings are in `WebApi/nlog.config`.
- **Request tracking**: `RatingMiddleware` records every request to `/api` in the `RATING` table, including the host, method, path, referer, user agent and time. Requests for static files are not recorded.
