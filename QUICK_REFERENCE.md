# HQ-Audit Quick Reference Guide

## Quick Start

### Starting the Application

**Backend**:
```bash
cd C:\Users\akrem\HQ_audit\HQAudit.API
dotnet run
# Runs on http://localhost:5004
```

**Frontend**:
```bash
cd C:\Users\akrem\HQ_audit\HQAudit.Web
ng serve
# Runs on http://localhost:4200
```

---

## Test Credentials

| Role | Email | Password | Access |
|------|-------|----------|--------|
| Admin | admin@hqaudit.com | TempP@ss123 | All features |
| Inspector | jean@example.com | Jean@1234 | Audits only |
| Inspector | marie@example.com | Marie@1234 | Audits only |
| Manager | pierre@example.com | Pierre@1234 | Management |

---

## Key Features by Role

### Admin
- ✅ User management (create, edit, delete, activate)
- ✅ Establishment management (CRUD)
- ✅ View all diagnostics
- ✅ System configuration
- ✅ View all reports
- ✅ Admin dashboard

### Manager
- ✅ Create establishments
- ✅ Edit establishments
- ✅ Assign staff to establishments
- ✅ View assigned establishment audits
- ✅ Manager dashboard
- ❌ Delete establishments
- ❌ Manage users

### Inspector
- ✅ Create diagnostics (audits)
- ✅ Add/edit/remove diagnostic items
- ✅ Submit completed diagnostics
- ✅ View all diagnostics (read-only)
- ✅ Inspector dashboard
- ❌ Create establishments
- ❌ Manage users
- ❌ Delete anything

---

## API Endpoints - Role Requirements

### Establishments
```
POST   /api/establishments          [Admin, Manager]
GET    /api/establishments          [All Authenticated]
GET    /api/establishments/{id}     [All Authenticated]
PUT    /api/establishments/{id}     [Admin, Manager]
DELETE /api/establishments/{id}     [Admin Only]
```

### Users
```
POST   /api/users                   [Admin Only]
GET    /api/users                   [Admin Only]
GET    /api/users/{id}              [Admin Only]
PUT    /api/users/{id}              [Admin Only]
DELETE /api/users/{id}              [Admin Only]
PATCH  /api/users/{id}/activate     [Admin Only]
```

### Diagnostics
```
POST   /api/diagnostics             [Admin, Inspector]
GET    /api/diagnostics             [All Authenticated]
GET    /api/diagnostics/{id}        [All Authenticated]
POST   /api/diagnostics/{id}/items  [Admin, Inspector]
PUT    /api/diagnostics/{id}/items/{itemId} [Admin, Inspector]
DELETE /api/diagnostics/{id}/items/{itemId} [Admin, Inspector]
POST   /api/diagnostics/{id}/submit [Admin, Inspector]
```

### Authentication
```
POST   /api/auth/login              [Anonymous]
POST   /api/auth/refresh            [Any User]
POST   /api/auth/logout             [Any User]
```

---

## Common Tasks

### Login and Get Token
```powershell
$body = @{
    email = "admin@hqaudit.com"
    password = "TempP@ss123"
} | ConvertTo-Json

$response = Invoke-WebRequest -Uri "http://localhost:5004/api/auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body

$token = ($response.Content | ConvertFrom-Json).data.accessToken
Write-Host $token
```

### Make Authenticated Request
```powershell
$headers = @{
    Authorization = "Bearer $token"
    "Content-Type" = "application/json"
}

$result = Invoke-WebRequest -Uri "http://localhost:5004/api/diagnostics" `
    -Headers $headers `
    -Method GET

$result.Content | ConvertFrom-Json | ConvertTo-Json
```

### Create a New Diagnostic
```powershell
$body = @{
    establishmentId = "550e8400-e29b-41d4-a716-446655440000"
    inspectorId = "660e8400-e29b-41d4-a716-446655440000"
    diagnosticDate = ([DateTime]::UtcNow).ToString("o")
    notes = "Sample diagnostic"
} | ConvertTo-Json

$result = Invoke-WebRequest -Uri "http://localhost:5004/api/diagnostics" `
    -Method POST `
    -Headers $headers `
    -Body $body

$result.Content | ConvertFrom-Json | ConvertTo-Json
```

---

## Files & Locations

### Backend Code
```
C:\Users\akrem\HQ_audit\
├── HQAudit.API\
│   ├── Controllers\
│   │   ├── EstablishmentsController.cs [ROLE-PROTECTED]
│   │   ├── UsersController.cs [ROLE-PROTECTED]
│   │   ├── DiagnosticsController.cs [ROLE-PROTECTED]
│   │   └── AuthController.cs
│   └── Program.cs
├── HQAudit.Infrastructure\
│   ├── Data\
│   │   ├── ApplicationDbContext.cs [SCHEMA-UPDATED]
│   │   └── DbInitializer.cs [TEST-USERS-ADDED]
│   └── Services\
│       ├── EstablishmentService.cs
│       ├── DiagnosticService.cs
│       └── AuthenticationService.cs
└── HQAudit.Domain\
    ├── Entities\
    │   ├── Diagnostic.cs [PHOTOS-FIXED]
    │   ├── DiagnosticItem.cs [PHOTOS-FIXED]
    │   └── ...
    └── Interfaces\
```

### Frontend Code
```
C:\Users\akrem\HQ_audit\HQAudit.Web\src\app\
├── modules\
│   ├── dashboard\
│   ├── establishments\
│   ├── diagnostics\ [UPDATED]
│   ├── criteria\
│   ├── alerts\
│   ├── reports\
│   ├── users\
│   └── audit-logs\
├── core\
│   ├── services\ [API-READY]
│   ├── guards\
│   └── interceptors\
└── shared\
    ├── components\
    └── models\
```

---

## Database Schema Changes

### Diagnostic Table
```sql
CREATE TABLE Diagnostics (
    Id TEXT PRIMARY KEY,
    EstablishmentId TEXT NOT NULL,
    InspectorId TEXT NOT NULL,
    DiagnosticDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FinalScore REAL,
    Status TEXT DEFAULT 'Draft',
    Notes TEXT,
    PhotosJson TEXT,              -- NEW COLUMN
    NextAuditDate DATETIME,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    CreatedBy TEXT,
    UpdatedAt DATETIME,
    UpdatedBy TEXT,
    IsDeleted BOOLEAN DEFAULT FALSE
);
```

### DiagnosticItems Table
```sql
CREATE TABLE DiagnosticItems (
    Id TEXT PRIMARY KEY,
    DiagnosticId TEXT NOT NULL,
    CriterionId TEXT NOT NULL,
    Score INTEGER,
    Comment TEXT,
    PhotosJson TEXT,              -- NEW COLUMN
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    CreatedBy TEXT,
    UpdatedAt DATETIME,
    UpdatedBy TEXT,
    IsDeleted BOOLEAN DEFAULT FALSE
);
```

---

## Troubleshooting

### Backend Won't Start
```powershell
# Check if port 5004 is in use
netstat -ano | findstr :5004

# Kill the process using port 5004
taskkill /PID <PID> /F

# Clean and rebuild
cd C:\Users\akrem\HQ_audit
dotnet clean
dotnet build
dotnet run
```

### Database Issues
```powershell
# Delete the database file
Remove-Item -Path "hqaudit_dev.db" -Force

# Backend will recreate it on next run
dotnet run
```

### Authorization Denied (403)
```
Possible causes:
1. Invalid/expired JWT token → Re-login
2. Insufficient permissions → Use different user role
3. Token doesn't include role claims → Check token in jwt.io
```

### Frontend Can't Connect to Backend
```
Check:
1. Backend is running on http://localhost:5004
2. CORS is enabled in Program.cs
3. Network connectivity
4. Check browser console for errors
```

---

## Development Tips

### Enable Debug Logging
```csharp
// In Program.cs
builder.Logging.SetMinimumLevel(LogLevel.Debug);
```

### View JWT Token Contents
```
Go to https://jwt.io
Paste your token to see decoded claims including roles
```

### Test Role Authorization
```powershell
# Login as Inspector
$token1 = Get-Token "jean@example.com" "Jean@1234"

# Try to create user (should fail)
Invoke-Request "POST" "/api/users" $token1  # 403 Forbidden

# Login as Admin
$token2 = Get-Token "admin@hqaudit.com" "TempP@ss123"

# Try to create user (should succeed)
Invoke-Request "POST" "/api/users" $token2  # 201 Created
```

---

## Important Notes

⚠️ **Development Only**:
- Test passwords are weak (change in production)
- Tokens don't expire in dev mode (set expiration in production)
- CORS allows all origins (restrict in production)
- Database is unencrypted SQLite (use PostgreSQL in production)

✅ **Already Implemented**:
- Password hashing with Identity Framework
- JWT token-based authentication
- Role-based authorization
- Soft delete for data preservation
- Audit trail (CreatedBy, UpdatedBy)
- Exception handling and logging

---

## Key Documents

1. **CRITICAL_ISSUES_RESOLUTION.md** - Detailed resolution of 3 critical issues
2. **SECURITY_IMPLEMENTATION.md** - Authorization matrix and testing
3. **FRONTEND_IMPROVEMENTS_ROADMAP.md** - Next features and enhancements

---

## Contact & Support

For issues or questions:
1. Check the relevant documentation file
2. Review the source code comments
3. Check terminal/console output for error messages
4. Verify test account credentials

---

**Last Updated**: February 9, 2026  
**Build Status**: ✅ Success  
**Ready for**: Development & Testing
