\# PersonalFinanceTracker API



A secure personal finance management REST API built with ASP.NET Core and .NET 10. The application enables users to manage income, expenses and financial categories, while providing financial summaries and transaction filtering.



\## Overview



PersonalFinanceTracker is a backend application designed to help users track their personal finances through authenticated API endpoints.



The application uses JWT authentication, Entity Framework Core and SQL Server to manage financial data while ensuring that users can only access their own records.



\## Key Features



\- User registration and authentication.

\- JWT-based authentication and protected endpoints.

\- Secure password hashing.

\- Personal income and expense management.

\- Category creation and management.

\- Transaction creation, retrieval, updating and deletion.

\- Financial summaries showing income, expenses and balance.

\- Monthly financial summaries.

\- Transaction filtering and pagination.

\- User-specific data isolation.

\- Request validation and appropriate HTTP responses.

\- Automated integration testing.



\## Technology Stack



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

| Architecture | Clean Architecture |



\## Architecture



The solution follows a layered Clean Architecture approach.



```text

PersonalFinanceTracker

│

├── PersonalFinanceTracker.API

│   ├── Controllers

│   ├── DTOs

│   ├── Middleware / Configuration

│   └── Program.cs

│

├── PersonalFinanceTracker.Application

│

├── PersonalFinanceTracker.Domain

│   └── Entities

│

├── PersonalFinanceTracker.Infrastructure

│   ├── Data

│   └── Migrations

│

└── PersonalFinanceTracker.Tests

&#x20;   └── Integration

```



\### Project Responsibilities



\- \*\*API:\*\* HTTP endpoints, authentication, request handling and API configuration.

\- \*\*Application:\*\* Application-level functionality and business use cases.

\- \*\*Domain:\*\* Core business entities and domain models.

\- \*\*Infrastructure:\*\* Database access, Entity Framework Core and migrations.

\- \*\*Tests:\*\* Automated tests covering API behaviour and validation.



\## Main API Endpoints



| Method | Endpoint | Description |

|---|---|---|

| POST | `/api/Auth/register` | Register a new user |

| POST | `/api/Auth/login` | Authenticate a user |

| GET | `/api/Profile` | Retrieve the authenticated user's profile |

| GET | `/api/Category` | Retrieve the user's categories |

| POST | `/api/Category` | Create a category |

| GET | `/api/Transaction` | Retrieve and filter transactions |

| POST | `/api/Transaction` | Create a transaction |

| PUT | `/api/Transaction/{id}` | Update a transaction |

| DELETE | `/api/Transaction/{id}` | Delete a transaction |

| GET | `/api/FinancialSummary` | Retrieve financial summary |

| GET | `/api/FinancialSummary/monthly` | Retrieve monthly financial summary |



Protected endpoints require a valid JWT Bearer token.



\## Database



The application uses SQL Server with Entity Framework Core.



Main entities:



\- User

\- Category

\- Transaction



The database enforces relationships between users, categories and transactions. User-specific queries ensure that financial records are isolated between accounts.



\## Getting Started



\### Prerequisites



\- .NET 10 SDK

\- Microsoft SQL Server

\- Visual Studio 2022 or a compatible IDE

\- Git



\### 1. Clone the repository



```bash

git clone YOUR\_GITHUB\_REPOSITORY\_URL

cd PersonalFinanceTracker.API

```



\### 2. Configure User Secrets



Navigate to the API project:



```bash

cd PersonalFinanceTracker.API

dotnet user-secrets init

```



Configure the database connection and JWT settings using User Secrets:



```bash

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR\_SQL\_SERVER\_CONNECTION\_STRING"

dotnet user-secrets set "Jwt:Key" "YOUR\_SECURE\_RANDOM\_SIGNING\_KEY"

dotnet user-secrets set "Jwt:Issuer" "PersonalFinanceTracker.API"

dotnet user-secrets set "Jwt:Audience" "PersonalFinanceTracker.Client"

dotnet user-secrets set "Jwt:ExpiryInMinutes" "60"

```



Use your own database connection and a secure signing key of at least 32 bytes. Never commit real credentials to source control.



\### 3. Apply database migrations



From the solution root:



```bash

dotnet ef database update --project PersonalFinanceTracker.Infrastructure --startup-project PersonalFinanceTracker.API

```



\### 4. Run the application



```bash

dotnet run --project PersonalFinanceTracker.API

```



Open the Swagger UI using the local HTTP address displayed by the application, followed by `/swagger`.



\### 5. Authenticate



1\. Register an account.

2\. Log in to receive a JWT.

3\. Use the Authorize option in Swagger.

4\. Enter the Bearer token.

5\. Test the protected endpoints.



\## Running Tests



Run the complete automated test suite from the solution root:



```bash

dotnet test

```



The current development test suite contains \*\*45 passing automated tests\*\*.



The tests include API integration coverage for financial summaries, authentication behaviour and invalid request handling.



\## Security Considerations



\- Passwords are hashed rather than stored as plain text.

\- Protected endpoints use JWT Bearer authentication.

\- Financial records are scoped to the authenticated user.

\- Request DTOs enforce input validation.

\- Local credentials are managed through User Secrets.

\- Sensitive configuration should never be committed to Git.



\## Future Improvements



Potential future enhancements include:



\- Recurring transactions.

\- Budget creation and monitoring.

\- Savings goals.

\- Financial reports and visual analytics.

\- Automated deployment pipeline.

\- Production hosting and monitoring.



\## Author



Developed as a personal software engineering portfolio project to demonstrate backend development, REST API design, authentication, database management, Clean Architecture and automated testing using the .NET ecosystem.



