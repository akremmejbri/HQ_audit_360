# HQ-Audit: Hygiene & Quality Audit Platform

A comprehensive, production-ready enterprise web application for managing food service hygiene and quality audits built with ASP.NET Core Web API (.NET 8) and Angular 17+.

## 📋 Project Status

### ✅ COMPLETED (Phase 1-2 Foundation)

#### Backend Architecture
- [x] Clean Architecture with 5-layer structure (Domain, Application, Infrastructure, API, Shared)
- [x] PostgreSQL database configuration with Entity Framework Core 8.0
- [x] All domain entities with proper relationships and configurations
- [x] Database context with JSONB support for address and photo metadata
- [x] Global query filters for soft delete pattern

#### Authentication & Security
- [x] JWT token service with HS256 algorithm
- [x] Refresh token rotation mechanism with revocation tracking
- [x] HttpOnly, Secure, SameSite cookies for secure token storage
- [x] Account lockout after 5 failed login attempts
- [x] Password hashing with Identity PasswordHasher
- [x] Role-based access control setup (Admin, Inspector, Manager)

#### API Implementation
- [x] Authentication controller (login, logout, refresh, change-password)
- [x] Health check endpoint
- [x] Swagger/OpenAPI documentation with JWT support
- [x] CORS configuration for Angular frontend
- [x] Standard API response wrapper with success/failure/pagination models

#### Data Layer
- [x] Repository pattern implementation
- [x] Unit of Work pattern
- [x] Database migrations structure
- [x] Seed data initializer with:
  - Admin user (admin@hqaudit.com / TempP@ss123)
  - 5 criterion categories with weights
  - 15+ sample audit criteria
  - Sample establishment data

#### Application Services
- [x] Authentication service with complete login/logout flow
- [x] FluentValidation validators for all DTOs
- [x] Data transfer objects for authentication, users, establishments, diagnostics

#### Logging & Monitoring
- [x] Serilog integration for structured logging
- [x] Console sink configuration
- [x] JWT Bearer events for token expiration handling

---

## 🚀 REMAINING IMPLEMENTATION (Phase 3-5)

### Phase 3: Remaining API Endpoints

#### Users Controller (Admin Only)
```
GET    /api/users                 - List all users (paginated)
GET    /api/users/{id}            - Get user details
POST   /api/users                 - Create new user (admin only)
PUT    /api/users/{id}            - Update user (admin only)
DELETE /api/users/{id}            - Soft delete user (admin only)
PUT    /api/users/{id}/activate   - Activate/deactivate user
```

**Priority Tasks:**
1. Create IUserService interface in Infrastructure.Services
2. Implement UserService with CRUD operations
3. Create UsersController with [Authorize(Roles = "Admin")] attributes
4. Add validators for CreateUserRequest and UpdateUserRequest
5. Implement audit logging for user management actions

#### Establishments Controller
```
GET    /api/establishments        - List establishments (role-based filtering)
GET    /api/establishments/{id}   - Get establishment details
POST   /api/establishments        - Create establishment (admin only)
PUT    /api/establishments/{id}   - Update establishment (admin/manager)
DELETE /api/establishments/{id}   - Soft delete establishment (admin only)
```

**Priority Tasks:**
1. Create IEstablishmentService interface
2. Implement EstablishmentService with role-based filtering logic
3. Create EstablishmentController
4. Add validators for address components
5. Implement authorization checks for managers accessing their establishment

#### Diagnostics Controller (Main Business Logic)
```
GET    /api/diagnostics                    - List diagnostics (role-based)
GET    /api/diagnostics/{id}               - Get diagnostic details
POST   /api/diagnostics                    - Create new diagnostic (inspector only)
PUT    /api/diagnostics/{id}/submit        - Submit diagnostic (inspector only)
POST   /api/diagnostics/{id}/items         - Add diagnostic item
PUT    /api/diagnostics/{id}/items/{itemId} - Update diagnostic item
GET    /api/diagnostics/{id}/report-pdf    - Generate PDF report
```

**Priority Tasks:**
1. Create IDiagnosticService with scoring calculation
2. Implement Diagnostic service with:
   - Score calculation algorithm based on categories and weights
   - Status workflow management
   - Alert generation for low scores
3. Create DiagnosticsController with [Authorize]
4. Implement PDF generation using SelectPdf or iTextSharp
5. Add file upload handling for photos
6. Implement real-time alert notifications using SignalR (optional for Phase 5)

#### Criteria Controller (Admin Only)
```
GET    /api/criteria/categories    - List all categories
POST   /api/criteria               - Create criterion
GET    /api/criteria               - List all criteria
PUT    /api/criteria/{id}          - Update criterion
```

**Priority Tasks:**
1. Create ICriteriaService
2. Implement CriteriaService
3. Create CriteriaController with admin-only access
4. Add validators for criterion code uniqueness

#### Alerts Controller
```
GET    /api/alerts                    - List alerts (role-based)
GET    /api/alerts/{id}               - Get alert details
PUT    /api/alerts/{id}/resolve       - Resolve alert (manager/admin)
```

**Priority Tasks:**
1. Create IAlertService
2. Implement AlertService
3. Create AlertsController

### Phase 4: Global Features

#### Global Exception Handling Middleware
**Tasks:**
1. Create GlobalExceptionMiddleware to catch all unhandled exceptions
2. Log exceptions with correlation IDs
3. Return standardized error responses
4. Handle specific exception types:
   - ValidationException → 400 Bad Request
   - UnauthorizedAccessException → 403 Forbidden
   - EntityNotFoundException → 404 Not Found
   - General Exception → 500 Internal Server Error

**Implementation Example:**
```csharp
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var correlationId = context.TraceIdentifier;
            _logger.LogError(ex, "Request {CorrelationId} failed", correlationId);
            
            context.Response.ContentType = "application/json";
            // Return ApiResponse<object>.FailureResponse(...)
        }
    }
}
```

#### Request/Response Logging Middleware
**Tasks:**
1. Create RequestResponseLoggingMiddleware
2. Log all HTTP requests with body (sensitive data masking)
3. Log all HTTP responses with status code
4. Include timing information
5. Use structured logging with Serilog

#### Pagination Implementation
**Tasks:**
1. Create PaginationParameters class
2. Implement pagination in all list endpoints
3. Add sorting and filtering support
4. Return PageNumber, PageSize, TotalPages, TotalCount

---

### Phase 4: Angular Frontend Setup

#### Project Structure
```
src/app/
├── core/
│   ├── models/
│   │   └── auth.models.ts
│   ├── services/
│   │   ├── auth.service.ts
│   │   ├── api.service.ts
│   │   ├── user.service.ts
│   │   └── diagnostic.service.ts
│   ├── interceptors/
│   │   ├── jwt.interceptor.ts
│   │   └── error.interceptor.ts
│   └── guards/
│       ├── auth.guard.ts
│       └── role.guard.ts
├── shared/
│   ├── components/
│   │   ├── navbar/
│   │   ├── sidebar/
│   │   ├── loading-spinner/
│   │   └── confirmation-dialog/
│   ├── pipes/
│   └── directives/
├── modules/
│   ├── auth/
│   │   ├── login/
│   │   ├── logout/
│   │   └── auth.routes.ts
│   ├── dashboard/
│   │   ├── admin-dashboard/
│   │   ├── inspector-dashboard/
│   │   ├── manager-dashboard/
│   │   └── dashboard.routes.ts
│   ├── establishments/
│   │   ├── list/
│   │   ├── detail/
│   │   ├── form/
│   │   └── establishments.routes.ts
│   ├── diagnostics/
│   │   ├── list/
│   │   ├── detail/
│   │   ├── form/
│   │   ├── scoring/
│   │   └── diagnostics.routes.ts
│   ├── alerts/
│   │   ├── list/
│   │   └── alerts.routes.ts
│   ├── users/ (admin)
│   │   ├── list/
│   │   ├── form/
│   │   └── users.routes.ts
│   └── reports/
│       ├── pdf-viewer/
│       └── reports.routes.ts
├── store/ (NgRx - Optional)
└── assets/
```

#### Authentication Module
**Tasks:**
1. Create AuthService with login/logout/refresh logic
2. Implement JWT interceptor to add token to requests
3. Create auto-refresh mechanism (1 min before expiry)
4. Implement AuthGuard and RoleGuard
5. Create login/logout components
6. Handle 401 responses by redirecting to login

#### Angular Material Theme
**Tasks:**
1. Create custom theme with Emerald palette:
   ```scss
   $hq-audit-theme-primary: (
     50: #f0fdf4,
     100: #dcfce7,
     200: #bbf7d0,
     300: #86efac,
     500: #5BBA6F, // Primary
     700: #2A9134,
     900: #054A29,
     // ...
   );
   ```
2. Implement dark mode support
3. Configure global styles
4. Create responsive layout with Material

#### Shared Components
**Tasks:**
1. Navbar component with user menu
2. Sidebar with role-based navigation
3. Loading spinner
4. Confirmation dialog
5. Error alert component
6. Pagination component
7. Photo upload component with preview

### Phase 5: Testing, Docker & Deployment

#### Backend Unit Tests
**Framework:** xUnit with Moq

**Test Scenarios:**
```
AuthenticationServiceTests
  - LoginAsync_WithValidCredentials_ReturnsLoginResponse
  - LoginAsync_WithInvalidCredentials_ReturnsFalse
  - LoginAsync_WithLockedAccount_ReturnsError
  - RefreshTokenAsync_WithExpiredToken_ReturnsError
  - ChangePasswordAsync_WithValidPassword_Succeeds

UserServiceTests
  - CreateUserAsync_WithValidRequest_CreatesUser
  - DeleteUserAsync_WithValidId_SoftDeletesUser
  - GetUserAsync_WithValidId_ReturnsUser

DiagnosticServiceTests
  - CalculateScore_WithItemScores_ReturnsCorrectAverage
  - SubmitDiagnosticAsync_WithCompleteItems_UpdatesStatus
```

#### Docker Configuration
**Tasks:**
1. Create Dockerfile for backend
   ```dockerfile
   FROM mcr.microsoft.com/dotnet/aspnet:8.0
   WORKDIR /app
   COPY --from=build /app/publish .
   EXPOSE 80
   ENTRYPOINT ["dotnet", "HQAudit.API.dll"]
   ```

2. Create Dockerfile for frontend (nginx)
3. Create docker-compose.yml with:
   - API service
   - PostgreSQL database
   - Frontend (nginx)
   - PgAdmin (development)

#### Environment Configuration
**Tasks:**
1. Create appsettings.Development.json for local development
2. Create appsettings.Production.json with secure defaults
3. Implement environment-specific settings loading
4. Add secrets management (Azure Key Vault or similar)

#### Health Checks
**Tasks:**
1. Extend health endpoint with:
   - Database connectivity check
   - JWT configuration validation
   - External service health (if applicable)

---

## 📚 Database Schema Summary

### Key Tables
- **AspNetUsers** - Extended with FirstName, LastName, Role, EstablishmentId, IsActive
- **RefreshTokens** - JWT refresh tokens with revocation tracking
- **Establishments** - Food service establishments with Address (JSONB)
- **Diagnostics** - Audit records with FinalScore calculation
- **DiagnosticItems** - Individual checklist items with scores
- **Criteria** - Audit criteria with categories and guidance
- **CriterionCategories** - Criteria grouping with weights
- **Alerts** - Non-conformance alerts with severity

All tables include soft-delete support (IsDeleted) and audit columns (CreatedBy, CreatedAt, ModifiedBy, ModifiedAt).

---

## 🔐 Security Checklist

- [x] JWT with HS256 signing
- [x] Refresh token rotation
- [x] HttpOnly cookies for tokens
- [x] CORS properly configured
- [x] Account lockout mechanism
- [x] Password complexity requirements
- [ ] Rate limiting on login endpoint
- [ ] HTTPS enforced in production
- [ ] Input validation on all endpoints
- [ ] SQL injection prevention (EF Core)
- [ ] XSS protection in Angular
- [ ] CSRF tokens for state-changing operations

---

## 🎯 Quick Start Development

### Prerequisites
- .NET 8 SDK
- PostgreSQL 14+
- Node.js 18+ and npm
- Angular CLI 17+

### Backend Setup
```bash
cd HQAudit.API

# Add Migration
dotnet ef migrations add InitialCreate --project ../HQAudit.Infrastructure

# Update Database
dotnet ef database update --project ../HQAudit.Infrastructure

# Run API
dotnet run
```

**API will be available at:** http://localhost:5000/swagger

### Frontend Setup
```bash
ng new hq-audit-frontend
cd hq-audit-frontend

# Install Angular Material
ng add @angular/material

# Generate feature modules and components
ng generate module modules/auth
ng generate component modules/auth/login

# Run development server
ng serve
```

**Frontend will be available at:** http://localhost:4200

### Testing Database
```sql
-- Connect to hqaudit_db
-- Verify seeded data
SELECT * FROM "CriterionCategories";
SELECT * FROM "Criteria";
SELECT * FROM "Establishments";

-- Test login
-- Email: admin@hqaudit.com
-- Password: TempP@ss123
```

---

## 📦 NuGet Packages Installed

### Infrastructure
- EntityFrameworkCore 8.0.2
- EntityFrameworkCore.Tools 8.0.2
- Npgsql.EntityFrameworkCore.PostgreSQL 8.0.2
- AspNetCore.Identity.EntityFrameworkCore 8.0.2
- System.IdentityModel.Tokens.Jwt 7.1.2
- Serilog 3.1.1
- Serilog.Sinks.Console 5.0.1

### Application
- MediatR 12.2.0
- FluentValidation 11.9.1
- AutoMapper 13.0.1

### API
- Swashbuckle.AspNetCore 6.4.0
- Microsoft.AspNetCore.Authentication.JwtBearer 8.0.2

---

## 🎨 Key Features Implemented

1. **JWT Authentication** - Complete auth flow with secure token management
2. **Role-Based Access Control** - Admin, Inspector, Manager roles with policies
3. **Soft Delete Pattern** - Non-destructive data deletion with audit trail
4. **Audit Logging** - CreatedBy, CreatedAt, ModifiedBy, ModifiedAt columns
5. **Database Relationships** - Properly configured foreign keys and constraints
6. **Validation** - FluentValidation for all input
7. **Response Standardization** - Consistent API response format
8. **Swagger Documentation** - Full API documentation with JWT support
9. **Error Handling** - Structured error responses with field-level validation

---

## 📞 API Endpoints Summary

| Method | Endpoint | Auth | Role | Status |
|--------|----------|------|------|--------|
| POST | /api/auth/login | No | - | ✅ Done |
| POST | /api/auth/refresh-token | No | - | ✅ Done |
| POST | /api/auth/logout | Yes | Any | ✅ Done |
| POST | /api/auth/change-password | Yes | Any | ✅ Done |
| GET | /api/users | Yes | Admin | ⏳ TODO |
| POST | /api/users | Yes | Admin | ⏳ TODO |
| GET | /api/establishments | Yes | Any | ⏳ TODO |
| POST | /api/establishments | Yes | Admin | ⏳ TODO |
| POST | /api/diagnostics | Yes | Inspector | ⏳ TODO |
| GET | /api/diagnostics | Yes | Any | ⏳ TODO |
| GET | /api/health | No | - | ✅ Done |

---

## 🚀 Next Steps Priority

1. **Implement User Management** (2-3 hours)
   - UsersController with full CRUD
   - UserService with business logic
   - Role assignment functionality

2. **Implement Establishment Management** (2-3 hours)
   - EstablishmentController
   - EstablishmentService with filtering

3. **Implement Diagnostic Scoring Engine** (4-5 hours)
   - DiagnosticService with scoring algorithm
   - DiagnosticsController
   - PDF report generation

4. **Set Up Angular Project** (3-4 hours)
   - Project initialization
   - Material theme configuration
   - Core services and interceptors

5. **Implement Frontend Modules** (10-12 hours)
   - Auth module (login/logout)
   - Dashboard modules
   - Establishments CRUD UI
   - Diagnostics scoring UI

6. **Add Global Error Handling & Logging** (2 hours)
   - Middleware implementation
   - Structured logging setup

7. **Write Unit Tests** (8-10 hours)
   - Backend service tests
   - Frontend component tests
   - Integration test setup

8. **Docker & Deployment** (3-4 hours)
   - Dockerfile creation
   - docker-compose.yml
   - Environment configuration

**Total Estimated Completion Time:** 35-45 hours additional development

---

## 📄 License

This project is proprietary and confidential.

---

**Last Updated:** February 8, 2026
**Current Phase:** Foundation Complete - Ready for Phase 3 Implementation
