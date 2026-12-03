# PersonalFinanceTracker API

A secure, RESTful personal finance management API built with **C#, ASP.NET Core Web API, and .NET 10**. It enables users to manage income, expenses, financial categories, and monthly financial summaries through authenticated API endpoints.

## Overview

PersonalFinanceTracker is a backend application designed to help individuals manage and monitor their finances.

The API uses JWT authentication to protect user accounts and ensures that users can access only their own financial records. It follows a layered architecture that separates API concerns, business logic, domain entities, and infrastructure.

## Key Features

- User registration and authentication
- JWT-based authentication and authorization
- Secure password hashing
- User profile retrieval
- Personal income and expense management
- Financial category creation and retrieval
- Transaction creation, retrieval, updating, and deletion
- Overall income, expense, and balance summaries
- Monthly financial summaries
- Transaction filtering and pagination
- User-specific data isolation
- Request validation and appropriate HTTP responses
- Automated unit and integration testing

## Technology Stack

| Area | Technology |
|---|---|
| Language | C# |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT Bearer Authentication |
| Password Security | ASP.NET Core Identity PasswordHasher |
| Testing | xUnit |
| API Documentation | Swagger / OpenAPI |
| Architecture | Layered Clean Architecture |

## Architecture

The solution follows a layered architecture with clear separation of responsibilities.

```text
PersonalFinanceTracker
│
├── PersonalFinanceTracker.API
│   ├── Controllers
│   ├── DTOs
│   ├── Properties
│   └── Program.cs
│
├── PersonalFinanceTracker.Application
│   ├── Interfaces
│   ├── Models
│   └── Services
│
├── PersonalFinanceTracker.Domain
│   └── Entities
│
├── PersonalFinanceTracker.Infrastructure
│   ├── Data
│   ├── Migrations
│   ├── Repositories
│   └── Security
│
└── PersonalFinanceTracker.Tests
    ├── Controllers
    └── Integration
```

### Project Responsibilities

- **API:** Handles HTTP requests, controllers, authentication, and API configuration.
- **Application:** Contains business services, application interfaces, and use-case logic.
- **Domain:** Contains the core business entities and domain models.
- **Infrastructure:** Handles database access, Entity Framework Core, repositories, migrations, and security implementations.
- **Tests:** Contains automated unit and integration tests.

## Main API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Authenticate a user |
| GET | `/api/Profile` | Retrieve the authenticated user's profile |
| GET | `/api/Category` | Retrieve user categories |
| POST | `/api/Category` | Create a category |
| GET | `/api/Transaction` | Retrieve and filter transactions |
| POST | `/api/Transaction` | Create a transaction |
| PUT | `/api/Transaction/{id}` | Update a transaction |
| DELETE | `/api/Transaction/{id}` | Delete a transaction |
| GET | `/api/FinancialSummary` | Retrieve overall financial summary |
| GET | `/api/FinancialSummary/monthly` | Retrieve monthly financial summary |

**Authentication:** Protected endpoints require a valid JWT Bearer token.

## Database

The application uses Microsoft SQL Server with Entity Framework Core.

### Main Entities

- **User:** Stores user account information.
- **Category:** Stores income and expense categories belonging to users.
- **Transaction:** Stores individual income and expense records.

Entity relationships and user-specific queries help maintain data ownership and prevent users from accessing another user's financial records.

## Getting Started

### Prerequisites

Before running the application, ensure you have:

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio 2022 or another compatible IDE
- Git
- Entity Framework Core CLI tools

### 1. Clone the repository

```bash
git clone https://github.com/emmex-devz/PersonalFinanceTracker.git
cd PersonalFinanceTracker
```

### 2. Configure User Secrets

Navigate to the API project:

```bash
cd PersonalFinanceTracker.API
dotnet user-secrets init
```

Configure your database connection and JWT settings:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_SQL_SERVER_CONNECTION_STRING"

dotnet user-secrets set "Jwt:Key" "YOUR_SECURE_RANDOM_SIGNING_KEY"

dotnet user-secrets set "Jwt:Issuer" "PersonalFinanceTracker.API"

dotnet user-secrets set "Jwt:Audience" "PersonalFinanceTracker.Client"

dotnet user-secrets set "Jwt:ExpiryInMinutes" "60"
```

Use your own SQL Server connection string and a secure JWT signing key of at least 32 bytes.

**Important:** Never commit actual database credentials or JWT signing keys to GitHub.

### 3. Apply Database Migrations

Return to the solution root:

```bash
cd ..
```

Apply the existing migrations:

```bash
dotnet ef database update --project PersonalFinanceTracker.Infrastructure --startup-project PersonalFinanceTracker.API
```

### 4. Build the Solution

```bash
dotnet build
```

### 5. Run the Application

```bash
dotnet run --project PersonalFinanceTracker.API
```

Open the Swagger UI using the local application address displayed in the terminal, followed by `/swagger`.

### 6. Authenticate and Test the API

1. Register a new account.
2. Log in with the registered credentials.
3. Copy the generated access token.
4. Select **Authorize** in Swagger.
5. Enter the token using the Bearer authentication format.
6. Test the protected API endpoints.

## Running Automated Tests

Run the complete test suite from the solution root:

```bash
dotnet test
```

### Current Test Status

**45 automated tests passing.**

The test suite includes coverage for:

- Authentication behaviour
- Financial summary calculations
- Monthly financial summaries
- Transaction and API behaviour
- Request validation
- User-specific data access

## Security Considerations

The application incorporates several security practices:

- Passwords are hashed rather than stored as plain text.
- JWT Bearer authentication protects secured endpoints.
- Financial records are scoped to the authenticated user.
- Request DTOs support input validation.
- Database credentials and JWT configuration are managed using User Secrets during development.
- Sensitive configuration should never be committed to source control.

## Future Improvements

Potential enhancements include:

- Recurring transactions
- Budget creation and monitoring
- Savings goals
- Financial reports and visual analytics
- Automated CI/CD deployment pipeline
- Production hosting and monitoring
- API rate limiting and enhanced observability

## Author

**Backend Developer | C# | .NET | ASP.NET Core**

Developed as a software engineering portfolio project to demonstrate backend development, REST API design, authentication and authorization, database management, layered architecture, and automated testing within the .NET ecosystem.

**Repository:** https://github.com/emmex-devz/PersonalFinanceTracker