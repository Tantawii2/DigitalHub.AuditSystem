# DigitalHub Audit System

## Project Structure

```
DigitalHub.AuditSystem/
│
├── DigitalHub.AuditSystem.API
│   └── Controllers/
│       ├── EnrollmentsController.cs   → POST /api/enrollments
│       └── AuditLogsController.cs     → GET /api/audit-logs
│
├── DigitalHub.AuditSystem.Application
│   ├── Abstractions/
│   │   ├── Background/
│   │   │   ├── AuditEvent.cs          → The event data sent to the queue
│   │   │   └── IAuditQueue.cs         → Interface for the queue
│   │   └── Persistence/
│   │       └── IApplicationDbContext.cs
│   └── Features/
│       ├── Enrollments/Commands/EnrollInCourse/
│       │   ├── EnrollInCourseCommand.cs
│       │   ├── EnrollInCourseCommandHandler.cs
│       │   └── EnrollInCourseResponse.cs
│       └── AuditLogs/Queries/GetAuditLogs/
│           ├── GetAuditLogsQuery.cs
│           ├── GetAuditLogsQueryHandler.cs
│           └── AuditLogDto.cs
│
├── DigitalHub.AuditSystem.Domain
│   └── Entities/
│       ├── User.cs
│       ├── Course.cs
│       ├── Enrollment.cs
│       └── AuditLog.cs
│
└── DigitalHub.AuditSystem.Infrastructure
    └── Persistence/
        ├── ApplicationDbContext.cs
        ├── Background/
        │   ├── InMemoryAuditQueue.cs      → Queue implementation using Channel
        │   └── AuditBackgroundService.cs  → Background worker
        ├── Configurations/                → EF Core entity configurations
        └── Seed/
            └── DbInitializer.cs           → Seeds Users and Courses on startup
```

---

## How the Audit System Works

1. User sends `POST /api/enrollments` with `UserId` and `CourseId`
2. The `EnrollInCourseCommandHandler` validates the request and saves the enrollment to the database
3. An `AuditEvent` is placed into the `InMemoryAuditQueue` (an in-memory Channel)
4. The API returns a response immediately — **without waiting for the audit to be saved**
5. In the background, `AuditBackgroundService` is always running and waiting for events
6. When it receives an event, it saves an `AuditLog` record to the database

```
POST /api/enrollments
        ↓
EnrollInCourseCommandHandler
        ↓
Save Enrollment to DB
        ↓
Push AuditEvent to Queue
        ↓
Return Response ✅
        ↓ (background)
AuditBackgroundService picks up event
        ↓
Save AuditLog to DB
```

---

## Steps to Run the Project Locally

### Requirements
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Steps

**1. Clone the repository**
```bash
git clone https://github.com/Tantawii2/DigitalHub.AuditSystem.git
cd DigitalHub.AuditSystem
```

**2. Run the project**
```bash
cd DigitalHub.AuditSystem.API
dotnet run
```

The database will be created and seeded automatically on first run.

**3. Open Swagger**

Navigate to:
```
http://localhost:5032/swagger
```

### Seed Data (ready to use)

| Type   | Id | Value                     |
|--------|----|---------------------------|
| User   | 1  | Omar Tantawy              |
| User   | 2  | Ali Zein                  |
| User   | 3  | Khaled Kassab             |
| User   | 4  | Mahmoud Elnabwy           |
| User   | 5  | endimohamed               |
| Course | 1  | ASP.NET Core Fundamentals |
| Course | 2  | Clean Architecture Basics |
| Course | 3  | CQRS			  |
| Course | 4  | Event Driven Architecture |


### Example Request

`POST /api/enrollments`
```json
{
  "userId": 1,
  "courseId": 1
}
```

`GET /api/audit-logs` — returns all audit logs ordered by newest first

---

## Git Branching Strategy

This project follows a structured Git branching workflow:

| Branch | Purpose |
|--------|---------|
| `main` | Stable production-ready code |
| `develop` | Main development branch |
| `feature/setup-solution` | Initial project and solution setup |
| `feature/domain-entities` | Added Domain entities (User, Course, Enrollment, AuditLog) |
| `feature/AddAppDbContext` | Added EF Core DbContext and configurations |
| `feature/CQRS` | Implemented CQRS pattern with MediatR |

All features were developed in separate branches and merged into `develop`.
