# Library Analytics

A modern .NET library analytics application developed as part of the Rebtel technical assignment.

The application provides insights into book borrowing patterns, borrower activity and estimated reading pace.

## Technology Stack

- .NET 10 / C#
- ASP.NET Core Web API
- gRPC / Protocol Buffers
- Entity Framework Core / SQLite
- OpenAPI / Scalar
- xUnit / Moq
- GitHub Actions

## Architecture

```text
REST Client
    |
Library.Api (REST API)
    |
    | gRPC
    |
Library.Service (Business Logic)
    |
    | EF Core
    |
SQLite
```

The REST API handles HTTP communication, request validation and error responses. The gRPC service handles business logic and database operations. Shared Protobuf contracts define communication between the two applications.

## Project Structure

```text
src/
├── Library.Api
├── Library.Contracts
├── Library.Service
└── Library.Warmup

tests/
├── Library.UnitTests
├── Library.IntegrationTests
└── Library.SystemTests
```

## Getting Started

**Prerequisite:** .NET 10 SDK.

Run the following commands from the repository root.

### Restore dependencies

```bash
dotnet restore
dotnet tool restore
```

### Initialize the database

```bash
dotnet ef database update --project src/Library.Service --startup-project src/Library.Service
```

Database migrations and sample data seeding are included. No external database server is required.

### Trust the development certificate

```bash
dotnet dev-certs https --trust
```

### Start the gRPC service

```bash
dotnet run --project src/Library.Service --launch-profile https
```

### Start the REST API

In a separate terminal:

```bash
dotnet run --project src/Library.Api --launch-profile https
```

The REST API address is displayed in the startup logs.

Interactive API documentation is available at `/scalar/v1` in the Development environment.

## API Endpoints

| Method | Endpoint                                                   |
| ------ | ---------------------------------------------------------- |
| GET    | `/api/books/most-borrowed?limit=10`                        |
| GET    | `/api/borrowers/most-active?from=2026-01-01&to=2026-03-31` |
| QUERY  | `/api/borrowers/most-active`                               |
| GET    | `/api/borrowers/1/reading-pace`                            |
| GET    | `/api/books/1/related-books?limit=10`                      |

The QUERY endpoint accepts the date range and result limit through a JSON request body.

Example requests are available in the API project's `.http` file.

## Business Rules

- **Most borrowed books:** Ranked by total borrowing events.
- **Most active borrowers:** Ranked by borrowing events initiated within the specified inclusive date range.
- **Reading pace:** Total pages divided by total borrowing duration in days. Only completed activities with positive durations are considered.
- **Related books:** Ranked by the number of distinct shared borrowers, excluding the original book.

Dates are interpreted using UTC. Ranking ties are resolved by entity identifiers. Reading pace assumes that the entire book is read during the borrowing period.

## Sample Data

The database is automatically populated with deterministic sample data when running the EF Core database update command.

The dataset includes:

- 6 books
- 5 borrowers
- 12 lending activities

Lending activities cover January to March 2026 and include completed loans, active loans, repeated borrowing, overlapping borrowing periods and zero-duration loans.

The dataset also includes a book and a borrower without lending history to demonstrate empty-result scenarios.

### Expected Results

| Scenario                            | Expected result                                                        |
| ----------------------------------- | ---------------------------------------------------------------------- |
| Most borrowed book                  | Clean Code — 4 borrowings                                              |
| Most active borrower (Jan–Mar 2026) | Erik Andersson — 4 borrowings                                          |
| Reading pace (Borrower ID 1)        | Approximately 44.08 pages/day                                          |
| Related books (Book ID 1)           | The Pragmatic Programmer and Design Patterns — 2 shared borrowers each |
| Related books (Book ID 6)           | Empty collection                                                       |
| Reading pace (Borrower ID 5)        | Null reading pace                                                      |

Seeding is idempotent, preventing duplicate seed records when database initialization is repeated.

## Warm-up Exercises

All four introductory exercises are implemented in `Library.Warmup`.

```bash
dotnet run --project src/Library.Warmup
```

## Testing

The solution includes four categories of automated tests:

| Category    | Scope                                   |
| ----------- | --------------------------------------- |
| Unit        | Individual methods                      |
| Integration | Business logic and SQLite queries       |
| Functional  | REST and gRPC behaviour                 |
| System      | Complete REST-to-gRPC-to-database flows |

Run all tests:

```bash
dotnet test
```

Run individual test projects:

```bash
dotnet test tests/Library.UnitTests
dotnet test tests/Library.IntegrationTests
dotnet test tests/Library.SystemTests
```

Tests use isolated in-memory SQLite databases and ASP.NET Core test hosts where applicable. No manual application startup or database initialization is required.

GitHub Actions automatically builds and tests the solution on Ubuntu and Windows.

## Design Decisions

- SQLite was selected to simplify setup while retaining relational database behaviour.
- Business logic is separated from transport contracts to improve maintainability and testability.
- EF Core is used directly without unnecessary repository abstractions.
- Centralized exception handling provides consistent gRPC status codes and HTTP Problem Details responses.
- System tests exercise real application components using in-memory transports without mocking business dependencies.

## Future Considerations

For production use, enhanced structured logging, distributed tracing, configurable gRPC deadlines, retries, circuit breakers and health checks could be introduced.

These were intentionally excluded to keep the implementation focused on the assignment requirements.

## AI Assistance

ChatGPT was used to assist with architectural discussions, implementation, testing and documentation.

All submitted code and architectural decisions have been reviewed and validated by me. I take full responsibility for the final implementation.
