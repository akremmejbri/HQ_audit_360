# HQ-Audit Security Implementation Guide

## Critical Security Issues Addressed

### ✅ 1. Granular Role-Based Authorization (COMPLETED)

**Issue Fixed**: Implemented role-based authorization across all sensitive API endpoints to prevent unauthorized users from performing restricted actions.

**Implementation Details**:

#### EstablishmentsController
- `POST /api/establishments` - **Restricted to**: Admin, Manager
- `PUT /api/establishments/{id}` - **Restricted to**: Admin, Manager  
- `DELETE /api/establishments/{id}` - **Restricted to**: Admin only
- `GET /api/establishments` - **Allowed for**: All authenticated users (read-only)

#### UsersController (Admin Functions)
- `POST /api/users` - **Restricted to**: Admin only
- `GET /api/users` - **Restricted to**: Admin only
- `PUT /api/users/{id}` - **Restricted to**: Admin only
- `PATCH /api/users/{id}/activate` - **Restricted to**: Admin only
- `DELETE /api/users/{id}` - **Restricted to**: Admin only
- `POST /api/users/{id}/assign-establishment` - **Restricted to**: Admin, Manager

#### DiagnosticsController
- `POST /api/diagnostics` - **Restricted to**: Admin, Inspector
- `POST /api/diagnostics/{id}/items` - **Restricted to**: Admin, Inspector
- `PUT /api/diagnostics/{id}/items/{itemId}` - **Restricted to**: Admin, Inspector
- `DELETE /api/diagnostics/{id}/items/{itemId}` - **Restricted to**: Admin, Inspector
- `POST /api/diagnostics/{id}/submit` - **Restricted to**: Admin, Inspector
- `GET /api/diagnostics` - **Allowed for**: All authenticated users (read-only)

**Code Example**:
```csharp
[Authorize(Roles = "Admin,Manager")]
[HttpPost]
public async Task<ActionResult<ApiResponse<EstablishmentResponse>>> CreateEstablishment(...)
```

**Testing Authorization**:
```powershell
# Login as Inspector (jean@example.com)
$token = "..." # Get JWT token from login

# This will succeed
GET /api/diagnostics -Headers @{Authorization="Bearer $token"}

# This will fail with 403 Forbidden
DELETE /api/establishments/{id} -Headers @{Authorization="Bearer $token"}
```

---

### ✅ 2. Photo Persistence Bug Fix (COMPLETED)

**Issue Fixed**: Removed `[NotMapped]` attributes from Photo properties and implemented proper database persistence for photo metadata using JSON storage.

**Changes Made**:

#### Domain Entity Changes (Diagnostic.cs)
```csharp
// BEFORE (NotMapped - not persisted)
[NotMapped]
public List<PhotoMetadata> Photos { get; set; } = new List<PhotoMetadata>();

// AFTER (Persisted as JSON)
public string? PhotosJson { get; set; }
```

#### DiagnosticItem Entity Changes
```csharp
// BEFORE (NotMapped - not persisted)
[NotMapped]
public List<PhotoMetadata> Photos { get; set; } = new List<PhotoMetadata>();

// AFTER (Persisted as JSON)
public string? PhotosJson { get; set; }
```

#### Database Configuration (ApplicationDbContext.cs)
```csharp
// Diagnostic table
entity.Property(e => e.PhotosJson).HasColumnType("TEXT");

// DiagnosticItem table  
entity.Property(e => e.PhotosJson).HasColumnType("TEXT");
```

**Data Persistence**:
- Photos are now serialized to JSON and stored in the database
- JSON structure: `[{"filePath": "...", "uploadDate": "...", "description": "..."}]`
- Survives database restarts and application redeployment
- Can be easily queried and indexed

---

## User Roles and Permissions Matrix

| Action | Admin | Manager | Inspector | Anonymous |
|--------|-------|---------|-----------|-----------|
| Create Establishment | ✅ | ✅ | ❌ | ❌ |
| Edit Establishment | ✅ | ✅ | ❌ | ❌ |
| Delete Establishment | ✅ | ❌ | ❌ | ❌ |
| View Establishments | ✅ | ✅ | ✅ | ❌ |
| Create Diagnostic | ✅ | ❌ | ✅ | ❌ |
| Edit Diagnostic Items | ✅ | ❌ | ✅ | ❌ |
| Submit Diagnostic | ✅ | ❌ | ✅ | ❌ |
| View Diagnostics | ✅ | ✅ | ✅ | ❌ |
| Manage Users | ✅ | ❌ | ❌ | ❌ |
| Create Users | ✅ | ❌ | ❌ | ❌ |
| Assign Users | ✅ | ✅ | ❌ | ❌ |

---

## Test User Accounts

### Admin Account
- **Email**: `admin@hqaudit.com`
- **Password**: `TempP@ss123`
- **Role**: Admin
- **Capabilities**: Full system access, user management, establishment management

### Inspector Accounts
- **Email**: `jean@example.com`
- **Password**: `Jean@1234`
- **Role**: Inspector
- **Capabilities**: Create and submit diagnostics, view establishments and results

- **Email**: `marie@example.com`
- **Password**: `Marie@1234`
- **Role**: Inspector
- **Capabilities**: Create and submit diagnostics, view establishments and results

### Manager Account
- **Email**: `pierre@example.com`
- **Password**: `Pierre@1234`
- **Role**: Manager
- **Capabilities**: Create establishments, assign staff, view diagnostics

---

## Implementation Checklist

- ✅ Granular role-based authorization on sensitive endpoints
- ✅ Role validation on EstablishmentsController
- ✅ Role validation on UsersController  
- ✅ Role validation on DiagnosticsController
- ✅ Photo metadata persistence implementation
- ✅ Database schema updated for JSON photo storage
- ✅ Test users created with different roles
- ✅ Solution builds without errors

---

## Future Security Enhancements

1. **Implement Resource-Level Authorization**
   - Prevent managers from viewing/editing other managers' establishments
   - Prevent inspectors from modifying diagnostics created by other inspectors
   
2. **Add Audit Logging**
   - Log all sensitive operations (delete, update, role changes)
   - Track who changed what and when
   
3. **Implement Rate Limiting**
   - Prevent brute force attacks on login endpoint
   - Limit API requests per user/IP
   
4. **Add Password Security**
   - Enforce password complexity requirements
   - Implement password reset functionality
   
5. **Implement Multi-Factor Authentication (MFA)**
   - Add TOTP/SMS-based MFA for admin accounts
   
6. **Add API Request Validation**
   - Input sanitization
   - File upload validation for photos
   
7. **Implement Data Encryption**
   - Encrypt sensitive photos at rest
   - Use HTTPS in production (already configured)

---

## Database Changes

When you restart the backend:
1. Delete `hqaudit_dev.db` if it exists
2. Run `dotnet run` from HQAudit.API directory
3. Database will be automatically recreated with new schema
4. Test users and sample data will be seeded

No manual migration steps required - EnsureCreated() handles schema creation.

---

## Verification Steps

1. **Test Admin Authorization**:
   ```powershell
   # Login as admin
   POST /api/auth/login
   Body: {"email": "admin@hqaudit.com", "password": "TempP@ss123"}
   
   # Create user (should succeed)
   POST /api/users
   Header: Authorization: Bearer {token}
   
   # Delete establishment (should succeed)
   DELETE /api/establishments/{id}
   Header: Authorization: Bearer {token}
   ```

2. **Test Inspector Authorization**:
   ```powershell
   # Login as inspector
   POST /api/auth/login
   Body: {"email": "jean@example.com", "password": "Jean@1234"}
   
   # Create diagnostic (should succeed)
   POST /api/diagnostics
   Header: Authorization: Bearer {token}
   
   # Create user (should fail with 403 Forbidden)
   POST /api/users
   Header: Authorization: Bearer {token}
   ```

3. **Test Photo Persistence**:
   ```csharp
   var diagnostic = await context.Diagnostics.FirstAsync();
   var photosJson = diagnostic.PhotosJson;
   var photos = JsonSerializer.Deserialize<List<PhotoMetadata>>(photosJson);
   ```

---

## Related Files Modified

- `HQAudit.API/Controllers/EstablishmentsController.cs` - Added role checks
- `HQAudit.API/Controllers/UsersController.cs` - Added role checks
- `HQAudit.API/Controllers/DiagnosticsController.cs` - Added role checks
- `HQAudit.Domain/Entities/Diagnostic.cs` - Replaced Photos with PhotosJson
- `HQAudit.Infrastructure/Data/ApplicationDbContext.cs` - Added PhotosJson column config
- `HQAudit.Infrastructure/Data/DbInitializer.cs` - Added test users with roles

---

**Last Updated**: February 9, 2026
**Build Status**: ✅ Successful (0 Errors)
