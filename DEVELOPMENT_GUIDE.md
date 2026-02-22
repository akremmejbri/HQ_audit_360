# Quick Reference Guide - HQ Audit Development

## Directory Structure
```
c:\Users\akrem\HQ_audit\
├── HQAudit.API/                 # ASP.NET Core API
├── HQAudit.Application/         # DTOs, Validators, Business Logic
├── HQAudit.Domain/              # Entities, Enums, Interfaces
├── HQAudit.Infrastructure/      # Services, Repositories, EF Core
├── HQAudit.Shared/              # Common types (ApiResponse, etc.)
├── HQAudit.Web/                 # Angular 17+ frontend
├── SESSION_PROGRESS.md          # Session summary
└── QUICK_START.md               # Original setup guide
```

## Running the Application

### Backend
```bash
cd HQAudit.API
dotnet run
# API: http://localhost:5000
```

### Frontend  
```bash
cd HQAudit.Web
ng serve
# App: http://localhost:4200
```

## Key Endpoints (To Be Implemented)

```
AUTH
POST   /api/auth/login            - Login user
POST   /api/auth/refresh          - Refresh JWT token
POST   /api/auth/change-password  - Change password

USERS
GET    /api/users                 - List all users (Admin)
GET    /api/users/{id}            - Get user by ID (Admin)
POST   /api/users                 - Create new user (Admin)
PUT    /api/users/{id}            - Update user (Admin)
DELETE /api/users/{id}            - Delete user (Admin)
PATCH  /api/users/{id}/activate   - Toggle user active status (Admin)
POST   /api/users/{id}/assign-establishment/{estId} - Assign user to establishment (Admin)

ESTABLISHMENTS
GET    /api/establishments        - List all establishments
GET    /api/establishments/{id}   - Get establishment details
POST   /api/establishments        - Create establishment (Manager/Admin)
PUT    /api/establishments/{id}   - Update establishment (Manager/Admin)
DELETE /api/establishments/{id}   - Delete establishment (Admin)

DIAGNOSTICS
GET    /api/diagnostics                          - List all diagnostics
GET    /api/diagnostics/{id}                     - Get diagnostic details
POST   /api/diagnostics                          - Create diagnostic
PUT    /api/diagnostics/{id}                     - Update diagnostic
DELETE /api/diagnostics/{id}                     - Delete diagnostic
POST   /api/diagnostics/{id}/items               - Add item to diagnostic
PUT    /api/diagnostics/{id}/items/{itemId}      - Update diagnostic item
DELETE /api/diagnostics/{id}/items/{itemId}      - Remove item from diagnostic
POST   /api/diagnostics/{id}/submit              - Submit diagnostic for approval
GET    /api/diagnostics/{id}/report              - Generate PDF report

CRITERIA
GET    /api/criteria                             - List criteria with pagination
GET    /api/criteria/{id}                        - Get criterion by ID
GET    /api/criteria/code/{code}                 - Get criterion by code
POST   /api/criteria                             - Create criterion (Admin)
PUT    /api/criteria/{id}                        - Update criterion (Admin)
DELETE /api/criteria/{id}                        - Delete criterion (Admin)
GET    /api/criteria/categories                  - List categories
GET    /api/criteria/categories/{id}             - Get category by ID
GET    /api/criteria/category/{categoryId}       - Get criteria for category

ALERTS
GET    /api/alerts                               - List alerts with filtering
GET    /api/alerts/{id}                          - Get alert by ID
GET    /api/alerts/unresolved                    - Get unresolved alerts
GET    /api/alerts/critical                      - Get critical alerts
POST   /api/alerts/{id}/resolve                  - Resolve alert
GET    /api/alerts/stats                         - Get alert statistics
```

## Angular Component Structure

### Generated So Far
```
src/
├── app/
│   ├── services/
│   │   └── auth.service.ts        ✅ Login, logout, token refresh
│   ├── interceptors/
│   │   └── auth.interceptor.ts    ✅ Token injection, 401 handling
│   ├── pages/
│   │   └── login/                 ✅ Login form & UI
│   └── app.component.ts           ✅ Root component
├── styles/
│   └── theme.scss                 ✅ Material theme (Emerald)
└── styles.scss                    ✅ Global styles
```

### To Be Created
```
src/
├── app/
│   ├── services/
│   │   ├── establishment.service.ts
│   │   ├── diagnostic.service.ts
│   │   ├── criteria.service.ts
│   │   └── alert.service.ts
│   ├── modules/
│   │   ├── establishment/
│   │   │   ├── list/
│   │   │   ├── detail/
│   │   │   ├── create/
│   │   │   └── edit/
│   │   ├── diagnostic/
│   │   │   ├── list/
│   │   │   ├── detail/
│   │   │   ├── create/
│   │   │   └── submit/
│   │   └── criteria/
│   │       ├── list/
│   │       ├── detail/
│   │       └── create/
│   ├── components/
│   │   ├── layout/
│   │   │   ├── header/
│   │   │   ├── sidebar/
│   │   │   └── footer/
│   │   ├── shared/
│   │   │   ├── confirm-dialog/
│   │   │   ├── error-dialog/
│   │   │   └── loading-spinner/
│   │   └── dashboard/
│   │       └── dashboard.component.ts
│   └── guards/
│       ├── auth.guard.ts
│       └── role.guard.ts
```

## Common Development Tasks

### Add New Feature Module
```bash
cd HQAudit.Web

# Generate module
ng generate module modules/feature-name --routing

# Generate components within module
ng generate component modules/feature-name/list
ng generate component modules/feature-name/detail
ng generate component modules/feature-name/create
```

### Create Service
```bash
cd HQAudit.Web
ng generate service services/feature-name
```

### Add Material Component
1. Import MatModule in component:
```typescript
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';

@Component({
  imports: [MatButtonModule, MatTableModule]
})
```

2. Use in template:
```html
<button mat-raised-button color="primary">Click me</button>
<table mat-table [dataSource]="dataSource">
  <!-- table columns -->
</table>
```

### Implement New Service Layer
1. Create interface in `HQAudit.Infrastructure/Services/IFeatureService.cs`
2. Create implementation in `HQAudit.Infrastructure/Services/FeatureService.cs`
3. Register in `HQAudit.API/Program.cs`:
```csharp
builder.Services.AddScoped<IFeatureService, FeatureService>();
```
4. Inject in controller:
```csharp
public class FeatureController : ControllerBase
{
    public FeatureController(IFeatureService service) { }
}
```

### Test Login Flow
1. Start backend: `dotnet run --project HQAudit.API`
2. Start frontend: `ng serve`
3. Navigate to http://localhost:4200
4. Try login with test credentials
5. Check browser console for any errors
6. Check Application tab for localStorage (accessToken, refreshToken, currentUser)

## Theme Colors

### Emerald Palette (Primary)
- Light: `#c6ebe1`
- Standard: `#42bba3` (Primary)
- Dark: `#34ad93`
- Very Dark: `#1f9779`

### Orange Palette (Accent)
- Light: `#ffcd80`
- Standard: `#ffa000` (Accent)
- Dark: `#f57c00`
- Very Dark: `#bf360c`

### Red Palette (Warn)
- Light: `#ef9a9a`
- Standard: `#f44336` (Warn)
- Dark: `#d32f2f`
- Very Dark: `#b71c1c`

## Common Issues & Solutions

### Issue: Angular Material not found
**Solution**: 
```bash
cd HQAudit.Web
npm install --legacy-peer-deps @angular/material @angular/cdk
```

### Issue: CORS errors when calling API
**Solution**: Ensure backend CORS is configured in Program.cs:
```csharp
var corsSettings = builder.Configuration.GetSection("Cors");
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", builder =>
        builder.WithOrigins(corsSettings["AllowedOrigins"]?.Split(',') ?? new[] { "http://localhost:4200" })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
    );
});
```

### Issue: 401 responses after token expires
**Solution**: AuthInterceptor automatically refreshes token (implemented). If still failing:
1. Check localStorage for tokens
2. Verify refresh endpoint is working
3. Check token expiration in jwt.io

### Issue: Build fails with TypeScript errors
**Solution**:
```bash
cd HQAudit.Web
npx tsc --noEmit  # Check for errors
npm install       # Update packages
ng build          # Rebuild
```

## Performance Tips

### Backend
- Use `.AsNoTracking()` for read-only queries
- Add database indexes on frequently queried columns
- Implement pagination for large result sets
- Use select projections to reduce data transfer

### Frontend
- Lazy load feature modules: `loadChildren: () => import('./modules/feature/feature.module').then(m => m.FeatureModule)`
- Use `OnPush` change detection strategy
- Unsubscribe from observables (or use async pipe)
- Preload critical data in route guards

## Useful Commands

```bash
# Backend
dotnet build                                    # Build solution
dotnet run --project HQAudit.API               # Run API
dotnet ef migrations add AddFeature             # Create migration
dotnet ef database update                       # Apply migrations

# Frontend
ng serve                                        # Dev server
ng build --configuration production             # Production build
ng test                                         # Run unit tests
ng lint                                         # Run linter
npm install package-name --legacy-peer-deps    # Add package
```

## API Response Format

All API responses follow this format:

```json
{
  "success": true,
  "message": "Operation successful",
  "data": {
    "id": "guid",
    "name": "example"
  },
  "errors": null
}
```

Error response:
```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": {
    "email": "Email is required",
    "password": "Password must be at least 8 characters"
  }
}
```

## Environment Variables

Create `.env.local` in HQAudit.Web root for development:
```
NG_APP_API_URL=http://localhost:5000/api
NG_APP_ENV=development
```

Access in code:
```typescript
const apiUrl = environment.apiUrl;
```

## Git Workflow

```bash
git add .
git commit -m "feat: Add feature name"
git push origin feature-branch

# For complete features
git checkout main
git merge feature-branch
git push origin main
```

Commit message conventions:
- `feat:` New feature
- `fix:` Bug fix
- `docs:` Documentation
- `style:` Code style (no logic change)
- `refactor:` Code restructuring
- `test:` Tests
- `chore:` Build/deps/tooling
