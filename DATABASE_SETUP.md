# Database Setup & Migration Guide

## Status

✅ **Migration Created**: `HQAudit.Infrastructure\Migrations\20260208184812_InitialCreate.cs`
- Database schema defined with all tables and relationships
- Ready to be applied to PostgreSQL

⏳ **Pending**: Apply migration to actual PostgreSQL database
- Requires PostgreSQL 14+ to be installed and running
- Current connection string expects: `localhost:5432/hqaudit_db` with `postgres/postgres` credentials

## Prerequisites

### 1. Install PostgreSQL 14+

**Windows:**
- Download from: https://www.postgresql.org/download/windows/
- During installation:
  - Remember the password for `postgres` user (default superuser)
  - Default port: 5432
  - Recommended: Enable "Launch Stack Builder at exit" to install pgAdmin

**macOS:**
```bash
brew install postgresql@14
brew services start postgresql@14
```

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get update
sudo apt-get install postgresql postgresql-contrib
sudo systemctl start postgresql
```

### 2. Verify PostgreSQL is Running

**Windows (PowerShell):**
```powershell
# Check if PostgreSQL service is running
Get-Service postgresql-x64-14

# Start it if needed
Start-Service postgresql-x64-14

# Or use psql to test connection
psql -U postgres -h localhost -p 5432
```

**macOS/Linux:**
```bash
# Test connection
psql -U postgres -h localhost -p 5432
```

Expected output: PostgreSQL prompt `postgres=#`

## Step 1: Create Database & User

### Option A: Using PowerShell/Command Line

```powershell
# Set environment variable for PostgreSQL password
$env:PGPASSWORD = "postgres"

# Create database
psql -U postgres -h localhost -p 5432 -c "CREATE DATABASE hqaudit_db OWNER postgres;"

# Verify creation
psql -U postgres -h localhost -p 5432 -c "\l"
```

Expected output shows `hqaudit_db` in database list.

### Option B: Using pgAdmin GUI

1. Open pgAdmin 4 (usually http://localhost:5050)
2. Right-click on "Databases"
3. Create Database
   - Name: `hqaudit_db`
   - Owner: `postgres`
   - Click Save

## Step 2: Verify Connection String

Ensure `appsettings.json` has correct credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=hqaudit_db;Username=postgres;Password=postgres;"
  }
}
```

**Note**: If you used a different password during PostgreSQL installation, update `Password=your_actual_password`

## Step 3: Apply Migration

Navigate to API project and run:

```powershell
cd c:\Users\akrem\HQ_audit\HQAudit.API

# Apply all pending migrations
dotnet ef database update --project ..\HQAudit.Infrastructure\HQAudit.Infrastructure.csproj --context ApplicationDbContext
```

**Expected Output:**
```
Build started...
Build succeeded.
Successfully applied migration '20260208184812_InitialCreate'
```

### If Migration Fails

**Error: "password authentication failed"**
- Verify PostgreSQL service is running
- Check password in appsettings.json matches PostgreSQL credentials
- Verify database `hqaudit_db` was created

**Error: "cannot connect to server"**
- PostgreSQL is not running
- Use: `Start-Service postgresql-x64-14` on Windows
- Or check that port 5432 is listening: `netstat -ano | findstr :5432`

**Error: "database does not exist"**
- Create the database using psql or pgAdmin (see Step 1)

## Step 4: Verify Database Schema

### Using SQL Query

```powershell
# Connect to database and list tables
$env:PGPASSWORD = "postgres"
psql -U postgres -d hqaudit_db -h localhost -p 5432 -c "\dt"
```

**Expected Tables:**
```
- public.AspNetRoles
- public.AspNetRoleClaims
- public.AspNetUserClaims
- public.AspNetUserLogins
- public.AspNetUserRoles
- public.AspNetUserTokens
- public.AspNetUsers
- public.CriterionCategories
- public.Criteria
- public.Establishments
- public.RefreshTokens
- public.Diagnostics
- public.DiagnosticItems
- public.Alerts
```

### Using pgAdmin GUI

1. Open pgAdmin 4
2. Servers → PostgreSQL 14 → Databases → hqaudit_db → Schemas → public → Tables
3. Verify all 14+ tables are present

## Step 5: Seed Initial Data

The `DbInitializer` will automatically run on first API startup if database is empty. It creates:

- **3 Roles**: Admin, Inspector, Manager
- **1 Admin User**:
  - Email: `admin@hqaudit.com`
  - Password: `TempP@ss123`
  - Role: Admin
  - ⚠️ **Important**: Change this password on first login in production!

- **5 Criterion Categories** with weights:
  - Hygiene (20%)
  - Facility (20%)
  - Storage (25%)
  - Pest Management (15%)
  - Documentation (20%)

- **15 Audit Criteria** with guidance:
  - HYG-001: Hand Hygiene Practices
  - HYG-002: Personal Protective Equipment
  - FAC-001: Facility Cleanliness
  - FAC-002: Equipment Maintenance
  - ... and more

- **1 Sample Establishment**:
  - Name: Green Valley Restaurant
  - Type: Restaurant
  - Manager: (Will be assigned during first API startup)

## Verify Seed Data

After running the API for the first time, verify seeding:

```sql
-- Check roles
SELECT * FROM "AspNetRoles";

-- Check users
SELECT "Id", "Email", "FirstName", "LastName", "Role", "IsActive" FROM "AspNetUsers";

-- Check criterion categories
SELECT * FROM "CriterionCategories" ORDER BY "Order";

-- Check criteria
SELECT "Code", "Description", "IsCritical", "MaxScore" FROM "Criteria" ORDER BY "Code";

-- Check establishments
SELECT "Name", "Type", "Phone", "Email" FROM "Establishments";
```

## Running Database Commands

### Create New Migration (after schema changes)

```powershell
cd HQAudit.API
dotnet ef migrations add MigrationName --project ..\HQAudit.Infrastructure --context ApplicationDbContext
```

### Remove Last Migration (before applying to database)

```powershell
dotnet ef migrations remove --force --project ..\HQAudit.Infrastructure --context ApplicationDbContext
```

### View Migration History

```powershell
dotnet ef migrations list --project ..\HQAudit.Infrastructure --context ApplicationDbContext
```

### Drop & Recreate Database (Development Only!)

⚠️ **WARNING**: This deletes all data. Use only in development!

```powershell
cd HQAudit.API
dotnet ef database drop --force --project ..\HQAudit.Infrastructure --context ApplicationDbContext
dotnet ef database update --project ..\HQAudit.Infrastructure --context ApplicationDbContext
```

## Next Steps After Setup

1. **Verify API can start**:
   ```powershell
   cd HQAudit.API
   dotnet run
   ```
   Should see database seeding logs if first run.

2. **Test login endpoint**:
   - Navigate to https://localhost:7266/swagger
   - Try logging in with `admin@hqaudit.com` / `TempP@ss123`

3. **Begin Phase 3 development**:
   - Implement Users API endpoints
   - Implement Establishments API endpoints
   - Implement Diagnostics scoring engine

## Troubleshooting

| Error | Solution |
|-------|----------|
| `password authentication failed` | Verify PostgreSQL is running and password is correct in appsettings.json |
| `Cannot connect to server at "localhost" (127.0.0.1):5432` | PostgreSQL not running. Start service or check port 5432 |
| `database hqaudit_db does not exist` | Create database using psql or pgAdmin (see Step 1) |
| `relation "AspNetRoles" does not exist` | Migration not applied. Run `dotnet ef database update` |
| `Column "CreatedBy" of relation "AspNetUsers" does not exist` | Run migrations again with correct project path |

## Files Reference

- **Migration File**: `HQAudit.Infrastructure\Migrations\20260208184812_InitialCreate.cs`
- **DbContext**: `HQAudit.Infrastructure\Data\ApplicationDbContext.cs`
- **Seeding Logic**: `HQAudit.Infrastructure\Data\DbInitializer.cs`
- **Connection Config**: `HQAudit.API\appsettings.json`
- **Database Models**: `HQAudit.Domain\Entities\*`

---

**Ready to apply migrations? Follow Steps 1-5 above and the database will be fully configured! 🚀**
