# HQ-Audit Platform - Quick Start Guide

## Prerequisites

Ensure you have the following installed:
- **.NET 8 SDK** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com)
- **PostgreSQL 14+** - Download from [postgresql.org](https://www.postgresql.org/download/)
- **pgAdmin 4** (Optional) - For database management
- **Git** - For version control

## Database Setup

### 1. Create PostgreSQL Database

```sql
-- Connect to PostgreSQL as superuser (postgres)
-- Create database
CREATE DATABASE hqaudit_db OWNER postgres;

-- Create user (optional, for security)
CREATE USER hqaudit_user WITH PASSWORD 'secure_password';
ALTER ROLE hqaudit_user SET client_encoding TO 'utf8';
ALTER ROLE hqaudit_user SET default_transaction_isolation TO 'read committed';
ALTER ROLE hqaudit_user SET default_transaction_deferrable TO on;
GRANT ALL PRIVILEGES ON DATABASE hqaudit_db TO hqaudit_user;
```

### 2. Verify Connection String

Open `HQAudit.API/appsettings.json` and verify:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=hqaudit_db;Username=postgres;Password=postgres;"
  }
}
```

Update credentials if you changed them.

## Backend Setup & Execution

### 1. Navigate to API Project

```bash
cd HQAudit.API
```

### 2. Apply Database Migrations

```bash
# Ensure you're in HQAudit.API directory
dotnet ef database update --project ../HQAudit.Infrastructure
```

This will:
- Create all database tables
- Set up relationships and constraints
- Run the DbInitializer seeding:
  - Create Admin, Inspector, Manager roles
  - Create admin@hqaudit.com (TempP@ss123)
  - Create 5 criterion categories with 15+ audit criteria
  - Create sample establishments

### 3. Run the API

```bash
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7266
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to stop.
```

### 4. Access API Documentation

Open browser and navigate to:
- **Swagger UI:** https://localhost:7266/swagger/index.html
- **Health Check:** https://localhost:7266/api/health

## Testing Authentication

### 1. Test Login Endpoint

Use Swagger UI or Postman:

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@hqaudit.com",
  "password": "TempP@ss123"
}
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "base64_encoded_refresh_token",
    "expiresIn": 15,
    "user": {
      "id": "guid",
      "email": "admin@hqaudit.com",
      "firstName": "Admin",
      "lastName": "User",
      "fullName": "Admin User",
      "role": "Admin",
      "establishmentId": null,
      "isActive": true,
      "lastLoginDate": "2026-02-08T12:00:00Z"
    }
  },
  "errors": null
}
```

### 2. Test with Access Token

Copy the `accessToken` from login response and use in Swagger:

1. Click the **Authorize** button in Swagger UI
2. Paste: `Bearer {accessToken}`
3. Click Authorize
4. Now all endpoints requiring auth will include the token

### 3. Test Refresh Token

```http
POST /api/auth/refresh-token
Content-Type: application/json

{
  "refreshToken": "base64_encoded_refresh_token_from_login"
}
```

This will:
- Validate the refresh token
- Generate new JWT access token
- Rotate the refresh token (old revoked, new issued)
- Return new tokens to client

## Database Verification

### 1. Connect to Database

Use pgAdmin or command line:

```bash
psql -U postgres -d hqaudit_db
```

### 2. Check Seeded Data

```sql
-- View all criterion categories
SELECT id, name, weight, "Order" FROM "CriterionCategories" WHERE "IsDeleted" = false;

-- View all criteria
SELECT id, code, "Description", "IsCritical", "MaxScore" FROM "Criteria" WHERE "IsDeleted" = false;

-- View establishments
SELECT id, "Name", "Type", "Phone", "Email" FROM "Establishments" WHERE "IsDeleted" = false;

-- View users (admin)
SELECT id, "Email", "FirstName", "LastName", "Role", "IsActive" FROM "AspNetUsers" WHERE "IsDeleted" = false;

-- View refresh tokens
SELECT "UserId", "Token", "ExpiresAt", "RevokedAt", "IsActive" FROM "RefreshTokens" LIMIT 5;
```

## Project Structure Overview

```
HQAudit/
├── HQAudit.Domain/              # Core domain entities & logic
│   ├── Entities/                # ApplicationUser, Establishment, Diagnostic, etc.
│   ├── Enums/                   # UserRole, EstablishmentType, DiagnosticStatus, etc.
│   ├── ValueObjects/            # Address, PhotoMetadata
│   └── Interfaces/              # IRepository<T>, IUnitOfWork
│
├── HQAudit.Application/         # Application logic & DTOs
│   ├── DTOs/
│   │   ├── Auth/                # LoginRequest, LoginResponse, ChangePasswordRequest
│   │   ├── Users/               # CreateUserRequest, UpdateUserRequest
│   │   ├── Establishments/      # CreateEstablishmentRequest, EstablishmentResponse
│   │   ├── Diagnostics/         # CreateDiagnosticRequest, DiagnosticResponse
│   │   └── Criteria/            # CriterionResponse, CreateCriterionRequest
│   └── Validators/              # FluentValidation validators
│
├── HQAudit.Infrastructure/      # Data access & external services
│   ├── Data/
│   │   ├── ApplicationDbContext # EF Core DbContext
│   │   ├── DbInitializer        # Database seeding
│   │   └── Migrations/          # EF Core migrations
│   ├── Authentication/          # JwtTokenService
│   ├── Services/                # AuthenticationService
│   └── Repositories/            # Repository<T>, UnitOfWork
│
├── HQAudit.API/                 # ASP.NET Core Web API
│   ├── Controllers/             # AuthController, HealthController
│   ├── Middleware/              # (To be implemented: Exception, Logging)
│   ├── Program.cs               # Startup configuration
│   ├── appsettings.json         # Configuration
│   └── appsettings.Development.json
│
├── HQAudit.Shared/              # Shared utilities
│   └── Common/
│       └── ApiResponse.cs       # Standard response models
│
└── HQAudit.sln                  # Solution file
```

## API Endpoints Available Now

### Authentication Endpoints

| Endpoint | Method | Auth Required | Description |
|----------|--------|---|---|
| `/api/auth/login` | POST | No | Login with email/password |
| `/api/auth/logout` | POST | Yes | Logout and revoke refresh token |
| `/api/auth/refresh-token` | POST | No | Refresh access token |
| `/api/auth/change-password` | POST | Yes | Change user password |

### Utility Endpoints

| Endpoint | Method | Auth Required | Description |
|----------|--------|---|---|
| `/api/health` | GET | No | Health check endpoint |
| `/swagger/index.html` | GET | No | API documentation |

## Common Issues & Solutions

### Issue: Database Connection Failed

**Error:** "No such host is known"

**Solution:**
```bash
# Verify PostgreSQL is running
# On Windows:
pg_isready -h localhost -p 5432

# On macOS/Linux:
sudo service postgresql status
```

### Issue: Migration Failed

**Error:** "The following explicit migrations have not been applied to the database"

**Solution:**
```bash
# Clear migrations (if in development)
dotnet ef migrations remove --force

# Reapply
dotnet ef database update --project ../HQAudit.Infrastructure
```

### Issue: Port Already in Use

**Error:** "Address already in use"

**Solution:**
```bash
# Find process using port 5000
netstat -ano | findstr :5000

# Or run on different port
dotnet run --urls="https://localhost:7777"
```

## Next Steps for Development

### Phase 3 (Recommended Next):

1. **Implement Users Controller**
   - CRUD operations for user management
   - Role assignment functionality
   - See `/api/users` endpoints specification

2. **Implement Establishments Controller**
   - CRUD for food establishments
   - Manager assignment
   - Role-based access control

3. **Implement Diagnostics Scoring Engine**
   - Core business logic for audit scoring
   - PDF report generation
   - Alert generation for issues

### Phase 4:
- Set up Angular 17+ frontend
- Create authentication UI
- Build diagnostic scoring interface

### Phase 5:
- Write comprehensive unit tests
- Set up Docker containerization
- Production deployment configuration

## Useful Commands

```bash
# Add new migration
dotnet ef migrations add MigrationName --project ../HQAudit.Infrastructure

# Remove last migration
dotnet ef migrations remove --force --project ../HQAudit.Infrastructure

# View migration history
dotnet ef migrations list --project ../HQAudit.Infrastructure

# Run specific database command
dotnet ef database update InitialCreate --project ../HQAudit.Infrastructure

# Drop and recreate database
dotnet ef database drop --force && dotnet ef database update --project ../HQAudit.Infrastructure

# Build solution
dotnet build

# Run tests (when implemented)
dotnet test
```

## Development Tips

1. **API Testing**: Use **Postman** or **Thunder Client** VS Code extension for API testing
2. **Database Viewing**: Use **pgAdmin 4** for visual database management
3. **Debug Mode**: Run with `dotnet run` in command line for detailed logs
4. **JWT Decoding**: Use [jwt.io](https://jwt.io) to decode and inspect JWT tokens
5. **Swagger Exploration**: Swagger is your best friend - explore all endpoints there first

## Environment Configuration

### Development (Default)
- Database: Local PostgreSQL
- CORS: http://localhost:4200
- JWT Expiration: 15 minutes
- Logging: Console + File (when configured)

### Production
Update `appsettings.Production.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Use connection pooling and secure password"
  },
  "JwtSettings": {
    "SecretKey": "Use very strong secret key (min 32 chars)",
    "ExpirationMinutes": 15
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft": "Warning"
    }
  }
}
```

## Support & Documentation

- **API Docs**: https://localhost:7266/swagger
- **Project Status**: See `PROJECT_STATUS.md` for detailed implementation progress
- **Issue Tracking**: (Create in your git repository)

---

**Happy Auditing! 🚀**

For questions or issues, refer to the PROJECT_STATUS.md file for detailed implementation roadmap and technical specifications.
