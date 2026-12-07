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

```mermaid
flowchart TD
    Client[REST Client] -->|HTTP| API[Library.Api]
    API -->|gRPC| Service[Library.Service]
    Service -->|EF Core| DB[(SQLite)]

    API -.-> Contracts[Library.Contracts]
    Service -.-> Contracts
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
│   ├── Infrastructure
│   ├── Services
│   └── Functional
│       ├── Api
│       └── Grpc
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

Default development addresses:

| Application | Address |
|---|---|
| REST API | `https://localhost:7126` |
| gRPC Service | `https://localhost:7260` |
| Scalar API Documentation | `https://localhost:7126/scalar/v1` |
| OpenAPI Specification | `https://localhost:7126/openapi/v1.json` |

Interactive API documentation is available in the Development environment.

## API Endpoints

| Method | Endpoint |
|---|---|
| GET | `/api/books/most-borrowed?limit=10` |
| GET | `/api/borrowers/most-active?from=2026-01-01&to=2026-03-31` |
| QUERY | `/api/borrowers/most-active` |
| GET | `/api/borrowers/1/reading-pace` |
| GET | `/api/books/1/related-books?limit=10` |

The QUERY endpoint demonstrates an alternative body-based approach to analytical requests, allowing future support for more complex filtering criteria. GET remains the primary method for the current use case due to its simplicity and wider interoperability.

Compatibility with clients, gateways and proxies should be evaluated before adopting QUERY in production.

Example requests, including validation and error scenarios, are available in the API project's `.http` file.

## Business Assumptions

The following assumptions were made when interpreting and implementing the library analytics requirements:

- **Most borrowed books:** Ranked by the total number of borrowing events, including repeated borrowing of the same book.
- **Most active borrowers:** Ranked by borrowing frequency rather than the number of distinct titles borrowed.
- **Date range:** Start and end calendar dates are inclusive at the REST API level. Internally, an inclusive start and exclusive end boundary is used. Activities are filtered by their borrowing date rather than their return date.
- **Reading pace:** Estimated at borrower level by dividing total pages by the accumulated duration of completed lending activities, assuming continuous reading and that the entire book is read during the borrowing period.
- **Overlapping lending periods:** Each lending duration is counted independently. The calculation represents pages per accumulated lending day rather than reading throughput over unique elapsed time.
- **Lending duration:** Fractional days are supported. Active lending activities and records with zero or negative durations are excluded from reading pace calculations.
- **Related books:** Ranked by the number of distinct shared borrowers, excluding the selected book itself. Popularity normalization is not applied.
- **Inventory:** Each book represents a title rather than an individually tracked physical copy.
- **Result limits:** Ranked endpoints return up to 10 results by default, with a supported limit range of 1–100. Pagination is not provided for the current top-N analytics use cases.
- **Ranking:** Results with equal counts are ordered by entity ID to ensure deterministic results.
- **Time zone:** All lending timestamps are treated as UTC.

### Missing and Empty Results

| Scenario | Behaviour |
|---|---|
| Unknown book requesting related books | HTTP 404 |
| Existing book without related books | HTTP 200 with an empty collection |
| Unknown borrower requesting reading pace | HTTP 404 |
| Existing borrower without qualifying completed lending activities | HTTP 200 with `pagesPerDay: null` |
| No borrowing activity within the requested date range | HTTP 200 with an empty collection |
| Invalid identifier, limit or date range | HTTP 400 |

An unavailable reading pace is represented as `null` rather than zero to distinguish insufficient data from a calculated result.

## Sample Data

The database is automatically populated with deterministic sample data when running the EF Core database update command.

The dataset includes:

- 6 books
- 5 borrowers
- 12 lending activities

Lending activities cover January to March 2026 and include completed loans, active loans, repeated borrowing and zero-duration loans.

The dataset also includes a book and a borrower without lending history to demonstrate empty-result scenarios.

### Expected Results

| Scenario | Expected result |
|---|---|
| Most borrowed book | Clean Code — 4 borrowings |
| Most active borrower (Jan–Mar 2026) | Erik Andersson — 4 borrowings |
| Reading pace (Borrower ID 1) | Approximately 44.08 pages/day |
| Related books (Book ID 1) | The Pragmatic Programmer and Design Patterns — 2 shared borrowers each |
| Related books (Book ID 6) | Empty collection |
| Reading pace (Borrower ID 5) | Null reading pace |

Seeding is idempotent, preventing duplicate seed records when database initialization is repeated.

The sample dataset is intended for functional verification rather than performance benchmarking.

## Warm-up Exercises

All four introductory exercises are implemented in `Library.Warmup`.

- Check whether a book ID is a power of two.
- Reverse a book title.
- Generate book title replicas.
- List odd-numbered book IDs.

```bash
dotnet run --project src/Library.Warmup
```

The algorithms are separated from console output to support independent unit testing.

## Testing

The solution includes four categories of automated tests organized across three test projects.

| Category | Project | Scope |
|---|---|---|
| Unit | Library.UnitTests | Individual methods and warm-up algorithms |
| Integration | Library.IntegrationTests | Business logic and relational database queries |
| Functional | Library.IntegrationTests | REST and gRPC endpoint behaviour |
| System | Library.SystemTests | Complete REST-to-gRPC-to-database flows |

Integration and functional tests are intentionally grouped within the same project to simplify dependency management and test infrastructure maintenance. They are logically separated through folders, namespaces and test categories, allowing independent execution without introducing additional project-level complexity.

Separate projects could be introduced if test volume, execution environments or CI requirements evolve.

### Run all tests

```bash
dotnet test
```

### Run individual test projects

```bash
dotnet test tests/Library.UnitTests
dotnet test tests/Library.IntegrationTests
dotnet test tests/Library.SystemTests
```

### Run functional tests independently

```bash
dotnet test tests/Library.IntegrationTests --filter "Category=Functional"
```

### Test Infrastructure

- Integration tests exercise business logic against isolated in-memory SQLite databases.
- REST functional tests mock the gRPC client to isolate HTTP behaviour.
- gRPC functional tests exercise the service against an isolated relational database.
- System tests exercise the complete application flow without mocking business dependencies, using in-memory transports rather than external network connections.

No manual application startup or database initialization is required.

### Continuous Integration

GitHub Actions automatically restores, builds and tests the solution on Ubuntu and Windows. Test results are published as workflow artifacts for inspection.

## Design Decisions

- **SQLite:** Selected to simplify setup while retaining relational database behaviour and supporting EF Core migrations.
- **Application boundaries:** REST communication, internal gRPC communication and business logic are separated to improve maintainability and testability.
- **Shared contracts:** Protobuf provides strongly typed communication between the API and service applications.
- **Data access:** EF Core is used directly without unnecessary repository abstractions.
- **Query projections:** LINQ projections retrieve the required fields without loading complete entity graphs.
- **Cancellation:** Cancellation tokens are propagated across the API, gRPC and database layers.
- **Exception handling:** Centralized exception handling provides consistent gRPC status codes and HTTP Problem Details responses.
- **Bounded results:** Ranked endpoints enforce result limits and deterministic ordering.
- **Testing:** Real relational database behaviour is tested using SQLite rather than relying exclusively on mocked persistence.
- **Scope:** The implementation focuses on the requested analytical read operations. Write operations and production infrastructure are considered future extensions.

## Database Performance

The current indexing strategy includes indexes on lending activity foreign keys and borrowing timestamps.

As the dataset grows, additional composite indexes could be evaluated against the analytical query patterns.

| Candidate index | Potential benefit |
|---|---|
| BookId, BorrowerId | Related book calculations |
| BorrowerId, BookId | Finding other books borrowed by shared borrowers |
| BorrowerId, ReturnedAt | Completed lending queries |
| BorrowedAt, BorrowerId | Date-based borrower rankings |

EF Core's `ToQueryString()` and SQLite's `EXPLAIN QUERY PLAN` can be used to inspect generated SQL, index utilization and query execution strategies.

Although ranked endpoints limit the number of returned records, aggregation and ranking may still require processing a substantial portion of the underlying dataset.

The reading pace calculation currently materializes relevant lending records before calculating durations. Database-side aggregation or precomputed metrics could be considered for larger workloads.

Performance improvements should be driven by representative datasets, query execution plans, response latency, memory usage and concurrent workload measurements.

Production-scale performance benchmarking is outside the scope of the current implementation.

## Future Improvements

The current implementation prioritizes correctness, maintainability and testability while maintaining clear application boundaries for future evolution.

The following improvements could be introduced based on actual business requirements and operational needs.

### Write Operations

Introduce endpoints for managing lending activities:

| Method | Proposed endpoint | Purpose |
|---|---|---|
| POST | `/api/lendings` | Register a new lending activity |
| PATCH | `/api/lendings/{id}/return` | Register a book return |

Additional considerations:

- Apply transactional consistency and business validation.
- Introduce optimistic concurrency to prevent conflicting updates.
- Support idempotency keys to prevent duplicate operations caused by client retries.
- Introduce physical inventory tracking if individual book copies and availability management become requirements.

### Analytics Improvements

- Support reading pace estimates at individual book or lending activity level.
- Merge overlapping lending intervals when calculating reading throughput over unique elapsed time.
- Evaluate Jaccard similarity or lift to reduce popularity bias in related book rankings.
- Introduce minimum shared-borrower thresholds to reduce misleading associations based on limited data.
- Consider precomputed book associations to reduce repeated aggregation of historical lending records.
- Support cursor-based pagination if full ranked browsing becomes a requirement.

### Scalability

- Replace SQLite with PostgreSQL or SQL Server to support concurrent workloads and independently deployed service instances.
- Horizontally scale the stateless API and service layers using appropriate load balancing.
- Introduce Redis caching for frequently requested analytics where justified by performance measurements.
- Evaluate composite indexes using representative datasets and query execution plans.
- Consider separate analytical read models or precomputed aggregations as lending data and analytical workloads grow.
- Introduce asynchronous analytics processing where eventual consistency is acceptable.

### Resilience

- Configure gRPC deadlines to bound downstream request execution.
- Introduce retry policies with exponential backoff and jitter for transient failures on safe or explicitly idempotent operations.
- Apply circuit breakers to prevent cascading failures.
- Introduce health and readiness checks to support reliable deployments.

### Event-Driven Architecture

- Publish domain events such as `BookBorrowed` and `BookReturned`.
- Use the Transactional Outbox pattern to persist business changes and outgoing events within the same database transaction.
- Introduce a message broker and background consumers for asynchronous analytics processing.
- Implement idempotent consumers to handle duplicate event delivery.
- Introduce dead-letter queues to isolate messages that repeatedly fail processing.
- Define acceptable consistency and data freshness requirements for analytical read models.

### Observability

- Introduce OpenTelemetry for distributed tracing and application metrics.
- Enhance structured logging with correlation identifiers.
- Monitor request latency, error rates, database performance and message processing.
- Establish performance baselines before introducing additional infrastructure.

### Proposed Production Architecture

The following diagram illustrates a potential evolution of the current architecture. Dashed components represent proposed improvements and are not part of the current implementation.

```mermaid
flowchart TD
    Client[REST Client] --> Gateway[API Gateway / Load Balancer]
    Gateway --> API[Library.Api Replicas]

    API -->|gRPC| Service[Library.Service Replicas]

    Service --> DB[(Relational Database)]
    Service --> Cache[(Redis Cache)]
    Service --> ReadModel[(Analytics Read Model)]

    DB --> Outbox[Outbox Publisher]
    Outbox --> Broker[Message Broker]

    Broker --> Worker[Analytics Consumer]
    Worker --> ReadModel
    Worker -. Cache Invalidation .-> Cache

    Broker --> DLQ[Dead Letter Queue]

    API -. Telemetry .-> Observability[OpenTelemetry]
    Service -. Telemetry .-> Observability
    Worker -. Telemetry .-> Observability

    classDef future stroke-dasharray:5 5
    class Gateway,DB,Cache,Outbox,Broker,Worker,ReadModel,DLQ,Observability future
```

The existing API and service boundaries would be retained while introducing independent scaling, resilient communication and asynchronous analytics processing.

These improvements have intentionally been left outside the current implementation to avoid introducing unnecessary complexity. Their adoption would depend on business requirements, workload characteristics, consistency expectations and operational needs.

## AI Assistance

ChatGPT was used to assist with architectural discussions, implementation, testing and documentation.

All submitted code and architectural decisions have been reviewed and validated by me. I take full responsibility for the final implementation.