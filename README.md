# FinanceTracker.API

A RESTful API for personal finance management built with **ASP.NET Core 8** following **Clean Architecture** principles. Supports JWT authentication, transaction tracking by category, and balance summaries.

## Architecture

```
FinanceTracker.API/
├── src/
│   ├── FinanceTracker.Core/          # Domain layer (entities, interfaces, DTOs)
│   ├── FinanceTracker.Infrastructure/ # Data layer (EF Core, repositories, services)
│   └── FinanceTracker.API/           # Presentation layer (controllers, middleware)
└── tests/
    └── FinanceTracker.Tests/         # Unit tests (xUnit + Moq + FluentAssertions)
```

## Tech Stack

| Concern | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 |
| Database | SQL Server |
| Authentication | JWT Bearer |
| Password Hashing | BCrypt.Net |
| Logging | Serilog |
| API Docs | Swagger / OpenAPI |
| Testing | xUnit, Moq, FluentAssertions |
| Containerization | Docker + Docker Compose |

## Endpoints

### Auth
| Method | Route | Description |
|---|---|---|
| POST | `/api/auth/register` | Create account |
| POST | `/api/auth/login` | Authenticate and get JWT token |

### Transactions *(requires JWT)*
| Method | Route | Description |
|---|---|---|
| GET | `/api/transactions` | List all transactions |
| GET | `/api/transactions/{id}` | Get transaction by ID |
| GET | `/api/transactions/summary` | Get income/expense/balance summary |
| POST | `/api/transactions` | Create transaction |
| PUT | `/api/transactions/{id}` | Update transaction |
| DELETE | `/api/transactions/{id}` | Delete transaction |

### Categories *(requires JWT)*
| Method | Route | Description |
|---|---|---|
| GET | `/api/categories` | List all categories |
| POST | `/api/categories` | Create category |
| PUT | `/api/categories/{id}` | Update category |
| DELETE | `/api/categories/{id}` | Delete category |

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server or Docker

### Option 1 — Docker Compose (recommended)

```bash
docker-compose up --build
```

API will be available at `http://localhost:8080/swagger`

### Option 2 — Local Setup

1. Update the connection string in `src/FinanceTracker.API/appsettings.json`
2. Apply migrations:

```bash
cd src/FinanceTracker.Infrastructure
dotnet ef database update --startup-project ../FinanceTracker.API
```

3. Run the API:

```bash
cd src/FinanceTracker.API
dotnet run
```

4. Open `https://localhost:5001/swagger`

### Running Tests

```bash
cd tests/FinanceTracker.Tests
dotnet test
```

## Design Decisions

- **Clean Architecture**: Core layer has zero external dependencies, enabling easy testability and swappability of infrastructure concerns.
- **Unit of Work + Repository Pattern**: Abstracts data access and groups related operations into atomic transactions.
- **Global Exception Middleware**: Centralizes error handling, mapping domain exceptions to appropriate HTTP status codes.
- **JWT with BCrypt**: Industry-standard authentication; passwords are never stored in plain text.

## License

MIT
