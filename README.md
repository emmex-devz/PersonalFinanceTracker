# PersonalFinanceTracker API

[![.NET Build and Test](https://github.com/emmex-devz/PersonalFinanceTracker/actions/workflows/dotnet.yml/badge.svg)](https://github.com/emmex-devz/PersonalFinanceTracker/actions/workflows/dotnet.yml)

A secure personal finance REST API built with **C#, ASP.NET Core Web API, .NET 10, and Microsoft SQL Server**.

PersonalFinanceTracker enables users to manage income, expenses, financial categories, and monthly financial summaries through authenticated API endpoints.

## Overview

PersonalFinanceTracker is a backend application designed to help individuals manage and monitor their finances.

The API uses JWT authentication to protect user accounts and ensures that users can access only their own financial records.

The solution follows a layered architecture that separates API concerns, business logic, domain entities, and infrastructure.

## Key Features

- User registration and authentication
- JWT-based authentication and authorization
- Secure password hashing
- Authenticated user profile retrieval
- Income and expense management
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
| Password Security | ASP.NET Core PasswordHasher |
| Testing | xUnit |
| API Documentation | Swagger / OpenAPI |
| CI | GitHub Actions |
| Architecture | Layered Architecture |

## Architecture

The solution uses a layered architecture with clear separation of responsibilities.

```text
PersonalFinanceTracker
│
├── PersonalFinanceTracker.API
│   ├── Controllers
│   ├── DTOs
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
| GET | `/api