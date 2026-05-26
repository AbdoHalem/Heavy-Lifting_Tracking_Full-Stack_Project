# ⚙️ HeavyLifting - Backend RESTful API

![.NET Core](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-388E3C?style=for-the-badge&logo=nuget&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Architecture](https://img.shields.io/badge/Clean_Architecture-brightgreen?style=for-the-badge)

## 📖 Overview

This repository contains the backend engine for the **HeavyLifting** fitness tracking platform. Built with **ASP.NET Core 8 Web API**, it serves as a secure, high-performance, and highly scalable RESTful API. 

The system is strictly designed using **Clean Architecture** and **SOLID Principles**, ensuring that business logic is completely isolated from frameworks, UI, and databases.

## 🏗️ System Architecture

The project is divided into four main layers to enforce separation of concerns and maintain a highly testable codebase:

1. **`HeavyLiftingTracker.Domain` (Core Layer):** - Contains Enterprise logic, Entities (`WorkoutSession`, `User`, `PersonalRecord`), Enums, and Custom Exceptions. 
   - Has **zero dependencies** on any other layer or external framework.

2. **`HeavyLiftingTracker.Application` (Use Cases):**
   - Contains business logic, Interfaces (Contracts), DTOs, and Mapping Profiles (`AutoMapper`).
   - Implements application-specific rules (e.g., Coach assignment logic, Premium subscription validations).

3. **`HeavyLiftingTracker.Infrastructure` (Data & External Services):**
   - Implements the **Repository Pattern** and **Unit of Work**.
   - Contains Entity Framework Core `DbContext`, database migrations, and Identity configurations.
   - Handles external integrations (Database, File Storage).

4. **`HeavyLiftingTracker.API` (Presentation Layer):**
   - Contains Controllers, Middlewares, and Dependency Injection setups.
   - Thin and clean controllers that only handle HTTP requests/responses and delegate the real work to the Application layer.

## 🚀 Key Features & Technical Highlights

### 1. Performance Optimization (Caching)
To minimize database roundtrips and improve response times, **In-Memory Caching** (`IMemoryCache`) is heavily utilized within the `WorkoutService` and `AnalyticsService`. 
- High-frequency data, such as *Personal Records (PRs)* and *30-Day Volume Stats*, are cached and invalidated dynamically when new workouts are logged.

### 2. Centralized Logging & Error Handling
- **Structured Logging:** Implemented using ASP.NET Core's `ILogger` (configurable with Serilog for production) to track execution flow, warnings, and system health.
- **Global Exception Middleware:** Catches unhandled exceptions at the pipeline level, logs the error details securely, and returns standardized, user-friendly JSON responses without exposing stack traces to the client.

### 3. Advanced Authentication & Authorization
- **JWT (JSON Web Tokens):** Stateless and secure endpoint protection.
- **Role-Based Access Control (RBAC):** Distinct privileges for `Trainee` and `Coach` roles.
- **Subscription-Based Logic:** Middleware-level checks to restrict premium endpoints (e.g., `/api/Profile/explore-coaches` and `/api/Profile/assign-coach`) to users with `SubscriptionPlan >= 1`.

### 4. Design Patterns Used
- **Repository Pattern:** Abstracts data access, making the application database-agnostic.
- **Dependency Injection (DI):** Heavily used for loose coupling.
- **DTO Pattern:** Ensures the API only exposes safe, flattened data, preventing Over-Posting attacks.

## 🗄️ Database & ORM

- **RDBMS:** Microsoft SQL Server.
- **ORM:** Entity Framework Core (Code-First Approach).
- **Relationships:** Complex EF relationships handling Trainee-to-Coach assignments (One-to-Many / Self-Referencing User configurations) and Cascade Delete behaviors for Workouts and Sets.

## 🌐 Hosting & Deployment

The API is deployed and hosted on **runasp.net** (A Windows IIS-based hosting environment). 

* **Database Hosting:** SQL Server hosted alongside the application.
* **CORS Policy:** Configured to accept secure requests from the Vercel-hosted Angular frontend. 
* *Note:* To resolve modern browser `Mixed Content` restrictions (HTTPS Frontend calling HTTP Backend), a reverse proxy was successfully implemented at the Edge network layer on the frontend side.

## 🛠️ Local Setup Instructions

To run this API locally on your machine:

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
Configure Connection String:
Update the appsettings.Development.json file in the API project with your local SQL Server instance:

```JSON
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=HeavyLiftingDB;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False"
}
```
### Apply Migrations:
Open the Package Manager Console (PMC) in Visual Studio or use the .NET CLI:

```Bash
dotnet ef database update --project HeavyLiftingTracker.Infrastructure --startup-project HeavyLiftingTracker.API
```
Run the Application:

```Bash
dotnet run --project HeavyLiftingTracker.API
```
Navigate to https://localhost:<port>/swagger to access the Swagger UI and test the endpoints.

## 👨‍💻 Author
Abdelrahman Abdelhalem

Software Engineer
