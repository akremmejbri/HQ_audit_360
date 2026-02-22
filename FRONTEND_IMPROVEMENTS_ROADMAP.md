# HQ-Audit Frontend Improvements Roadmap

## Overview
This document outlines recommended improvements and new features for the Angular frontend to enhance user experience, reporting capabilities, and operational efficiency.

---

## Phase 1: Role-Specific Dashboards (Priority: HIGH)

### 1.1 Admin Dashboard
**Location**: `src/app/modules/dashboard/pages/admin-dashboard.component.ts`

**Features to Implement**:
- System-wide statistics (total establishments, audits, users)
- User management quick access
- Recent audit results with score trends
- System health indicators
- User activity log summary
- Role distribution pie chart

**Mock Data Structure**:
```typescript
interface AdminDashboardData {
  totalEstablishments: number;
  totalDiagnostics: number;
  totalUsers: number;
  averageComplianceScore: number;
  recentDiagnostics: DiagnosticResponse[];
  usersByRole: { role: string; count: number }[];
  auditsScoringTrend: { date: string; score: number }[];
}
```

**Suggested Components**:
- Stats card grid (establishments, diagnostics, users, avg score)
- User distribution chart (Material Chart)
- Recent audits table with quick filters
- System alerts/notifications panel

---

### 1.2 Manager Dashboard  
**Location**: `src/app/modules/dashboard/pages/manager-dashboard.component.ts`

**Features to Implement**:
- Assigned establishments overview
- Staff/inspector assignments
- Audit schedule for assigned establishments
- Compliance summary for managed locations
- Action items and pending approvals

**Key Metrics**:
- Number of assigned establishments
- Average score across managed establishments
- Pending diagnostics count
- Upcoming scheduled audits
- Staff efficiency metrics

**Suggested Components**:
- Establishment cards showing current compliance status
- Calendar view of upcoming audits
- Inspector assignment table
- Compliance trend chart for each location

---

### 1.3 Inspector/Auditor Dashboard
**Location**: `src/app/modules/dashboard/pages/inspector-dashboard.component.ts`

**Features to Implement**:
- Assigned and upcoming audits
- Quick access to in-progress diagnostics
- Recent audit history
- Performance metrics (audits completed, avg score)

**Key Elements**:
- "Start New Audit" quick action button
- My Assignments table
- In-Progress Diagnostics list
- Recent Completed Audits
- Personal performance metrics

---

## Phase 2: Advanced Reporting & Analytics (Priority: HIGH)

### 2.1 Report Generation Page
**Location**: `src/app/modules/reports/pages/report-generator.component.ts`

**Report Types to Support**:

#### A. Compliance Report
```typescript
interface ComplianceReport {
  establishment: EstablishmentResponse;
  auditDate: Date;
  auditor: string;
  score: number;
  categoryScores: { category: string; score: number }[];
  complianceStatus: 'Pass' | 'Warning' | 'Fail';
  recommendations: string[];
  nextAuditDue: Date;
}
```

#### B. Trends Report
```typescript
interface TrendsReport {
  establishment: EstablishmentResponse;
  dateRange: { start: Date; end: Date };
  scoreHistory: { date: Date; score: number }[];
  improvementAreas: string[];
  regress ionAreas: string[];
  consistencyRating: number;
}
```

#### C. Comparative Report
```typescript
interface ComparativeReport {
  establishments: EstablishmentResponse[];
  dateRange: { start: Date; end: Date };
  scoreComparison: { name: string; score: number }[];
  categoryComparison: CategoryComparison[];
  topPerformers: EstablishmentResponse[];
  needsAttention: EstablishmentResponse[];
}
```

**Filter Capabilities**:
- Date range picker (start date, end date)
- Establishment multi-select
- Auditor filter
- Score range slider (e.g., 60-100)
- Category filter
- Status filter (Pass/Warning/Fail)

**Export Options**:
- PDF (professional format with logos, signatures)
- CSV (for data analysis)
- Excel (with charts)

**Implementation Components**:
```
src/app/modules/reports/
├── pages/
│   └── report-generator.component.ts
├── components/
│   ├── report-filters.component.ts
│   ├── compliance-report.component.ts
│   ├── trends-report.component.ts
│   ├── comparative-report.component.ts
│   └── export-options.component.ts
└── services/
    └── report-export.service.ts (PDF, Excel generation)
```

---

### 2.2 Analytics Dashboard
**Location**: `src/app/modules/analytics/pages/analytics-dashboard.component.ts`

**Visualizations**:

1. **Score Distribution Chart**
   - Histogram showing establishments by score ranges
   - X-axis: Score ranges (0-20, 20-40, etc.)
   - Y-axis: Number of establishments

2. **Compliance Trend Chart**
   - Line chart showing average score over time
   - Multiple lines for different establishments
   - Time-based aggregation (daily, weekly, monthly)

3. **Category Performance Chart**
   - Bar chart comparing scores across categories
   - Filter by establishment
   - Identify weakness areas

4. **Audit Frequency Heatmap**
   - Calendar view showing audit activity
   - Color intensity = audit count per day

5. **Inspector Performance Chart**
   - Compare auditors by number of audits
   - Average score of audits performed

**Implementation Libraries**:
- `ng2-charts` for chart components
- `@angular/material/datepicker` for date selection
- Custom canvas-based heatmap component

---

## Phase 3: Audit Scheduling & Calendar (Priority: MEDIUM)

### 3.1 Calendar View Component
**Location**: `src/app/modules/scheduling/pages/audit-calendar.component.ts`

**Features**:
- Monthly/weekly/daily calendar view
- Drag-and-drop audit scheduling
- Color-coded events (pending, scheduled, completed, overdue)
- Click to create new scheduled audit
- Show establishment details on event hover

**Data Model**:
```typescript
interface ScheduledAudit {
  id: string;
  establishmentId: string;
  establishmentName: string;
  scheduledDate: Date;
  inspectorId?: string;
  inspectorName?: string;
  status: 'Pending' | 'Scheduled' | 'Completed' | 'Overdue';
  priority: 'Low' | 'Medium' | 'High';
  notes?: string;
}
```

### 3.2 Audit Scheduling Form
**Location**: `src/app/modules/scheduling/pages/schedule-audit.component.ts`

**Form Fields**:
- Establishment selector (dropdown or multi-select)
- Preferred audit date (date picker)
- Inspector assignment (dropdown)
- Priority selector
- Recurring schedule option (one-time, weekly, monthly)
- Notes/comments (textarea)

**Validation**:
- Prevent scheduling audits in the past
- Warn if inspector is already assigned too many audits on that date
- Validate minimum days between audits for same establishment

---

## Phase 4: Corrective Action Management (Priority: MEDIUM)

### 4.1 Corrective Actions Module
**Location**: `src/app/modules/corrective-actions/`

**Data Model**:
```typescript
interface CorrectiveAction {
  id: string;
  diagnosticItemId: string;
  establishmentId: string;
  criterion: string;
  findingDescription: string;
  actionRequired: string;
  owner: string;
  dueDate: Date;
  status: 'Open' | 'In Progress' | 'Completed' | 'Overdue';
  completionDate?: Date;
  evidence?: string;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
```

**Pages**:

#### A. Corrective Actions List
- Filterable table showing all open actions
- Status badges (color-coded)
- Filter by: establishment, owner, due date, status
- Sort by: due date, owner, status
- Quick actions: edit, mark complete, reassign

#### B. Create/Edit Corrective Action
- Form with validation
- Link to diagnostic item
- Auto-populate criterion details
- Set responsibility and timeline
- Upload evidence documents

#### C. Corrective Actions Dashboard
- Summary statistics (open, completed, overdue)
- Chart showing actions by status
- Timeline view of upcoming due dates
- Performance metrics by owner

---

## Phase 5: Establishment Audit History (Priority: MEDIUM)

### 5.1 Establishment Detail Page Enhancement
**Location**: `src/app/modules/establishments/pages/establishment-detail.component.ts`

**New Tab: Audit History**

**Features**:
- Chronological list of all past diagnostics
- Each row shows:
  - Audit date
  - Auditor name
  - Score (with color indicator)
  - Status badge
  - Action buttons (view report, edit)
  
**Visualizations**:
- Score trend chart (line graph over time)
- Category performance comparison (bar chart)
- Recent findings summary
- Upcoming scheduled audits

**Implementation**:
```typescript
interface EstablishmentAuditHistory {
  establishment: EstablishmentResponse;
  diagnostics: DiagnosticResponse[];
  scoreHistory: { date: Date; score: number }[];
  categoryTrends: { category: string; history: ScorePoint[] }[];
  nextAuditDate?: Date;
}
```

---

## Phase 6: Public Status Page/Certificate (Priority: LOW)

### 6.1 Public Certificate View
**Location**: `src/app/modules/public/pages/establishment-certificate.component.ts`

**Features**:
- Publicly accessible page (no authentication required)
- Unique URL: `/certificate/{establishmentId}`
- Display:
  - Establishment name, location, license number
  - Latest audit score (with visual rating)
  - Audit date
  - Compliance status
  - QR code linking to this page
  - Valid from/until dates
  
**Styling**:
- Professional certificate layout
- Printable (optimized for PDF)
- Organization branding
- Security features (digital signature verification)

**Backend Endpoint**:
```
GET /api/public/establishments/{id}/certificate
Response: CertificateResponse {
  establishmentName: string;
  latestScore: number;
  auditDate: Date;
  statusMessage: string;
  validUntil: Date;
}
```

---

## Implementation Priority Guide

### Phase 1 (THIS SPRINT): 
- ✅ Role-based dashboard routing
- Role-specific dashboard components
- Mock data integration

### Phase 2 (NEXT SPRINT):
- Report generation framework
- PDF/Excel export services
- Analytics dashboard with charts

### Phase 3 (LATER):
- Calendar scheduling component
- Audit calendar backend integration
- Drag-drop functionality

### Phase 4-6 (FUTURE):
- Corrective actions CRUD
- Establishment audit history tab
- Public certificate page

---

## Technical Implementation Details

### New Service Files Required

```typescript
// src/app/core/services/reporting.service.ts
class ReportingService {
  generateComplianceReport(establishmentId, dateRange): Observable<Report>;
  generateTrendsReport(establishmentId, dateRange): Observable<Report>;
  generateComparativeReport(establishments, dateRange): Observable<Report>;
}

// src/app/core/services/export.service.ts
class ExportService {
  exportToPdf(report: Report): void;
  exportToExcel(data: any[]): void;
  exportToCsv(data: any[]): void;
}

// src/app/core/services/scheduling.service.ts
class SchedulingService {
  getScheduledAudits(dateRange): Observable<ScheduledAudit[]>;
  createScheduledAudit(audit: CreateScheduledAuditRequest): Observable<ScheduledAudit>;
  updateScheduledAudit(id, updates): Observable<ScheduledAudit>;
  deleteScheduledAudit(id): Observable<void>;
}

// src/app/core/services/analytics.service.ts
class AnalyticsService {
  getComplianceStats(filters): Observable<ComplianceStats>;
  getScoreTrends(dateRange, establishments): Observable<TrendData>;
  getInspectorMetrics(inspectorId?, dateRange?): Observable<InspectorMetrics>;
}
```

### Module Structure
```
src/app/modules/
├── dashboard/
│   ├── components/
│   │   ├── admin-dashboard/
│   │   ├── manager-dashboard/
│   │   └── inspector-dashboard/
│   └── pages/
│       └── dashboard-container.component.ts
├── reports/
│   ├── components/
│   │   ├── report-generator/
│   │   ├── compliance-report/
│   │   ├── trends-report/
│   │   └── export-dialog/
│   ├── pages/
│   │   └── reports.component.ts
│   └── services/
│       └── report.service.ts
├── analytics/
│   ├── components/
│   │   ├── compliance-chart/
│   │   ├── trend-chart/
│   │   ├── performance-chart/
│   │   └── heatmap/
│   ├── pages/
│   │   └── analytics.component.ts
│   └── services/
│       └── analytics.service.ts
├── scheduling/
│   ├── components/
│   │   ├── audit-calendar/
│   │   └── schedule-form/
│   ├── pages/
│   │   └── scheduling.component.ts
│   └── services/
│       └── scheduling.service.ts
├── corrective-actions/
│   ├── components/
│   │   ├── action-list/
│   │   ├── action-form/
│   │   └── action-dashboard/
│   ├── pages/
│   │   └── corrective-actions.component.ts
│   └── services/
│       └── corrective-action.service.ts
└── public/
    ├── pages/
    │   └── establishment-certificate.component.ts
    └── services/
        └── public.service.ts
```

---

## UI/UX Considerations

1. **Color Coding**:
   - Score ≥ 85: Green (#4caf50) - Excellent
   - Score 70-84: Orange (#ff9800) - Good
   - Score 50-69: Yellow (#ffc107) - Needs Improvement
   - Score < 50: Red (#f44336) - Critical

2. **Responsive Design**:
   - Mobile: Single column layouts
   - Tablet: Two column layouts
   - Desktop: Full charts and tables

3. **Accessibility**:
   - ARIA labels for charts
   - Keyboard navigation
   - Color-blind friendly alternates
   - High contrast mode support

---

## Performance Considerations

1. **Data Pagination**:
   - Load 25-50 items per page
   - Implement virtual scrolling for large lists
   
2. **Caching**:
   - Cache dashboard data for 5 minutes
   - Invalidate on new audit submission
   
3. **Lazy Loading**:
   - Load report generation components on-demand
   - Load chart libraries on analytics page init
   
4. **API Optimization**:
   - Batch requests where possible
   - Request only needed fields

---

## Testing Recommendations

1. **Unit Tests**:
   - Dashboard component data binding
   - Report generation logic
   - Filter/search functionality

2. **Integration Tests**:
   - End-to-end report workflow
   - Export functionality
   - Calendar date manipulation

3. **E2E Tests**:
   - Complete user journey for each role
   - Report generation and download
   - Scheduling workflow

---

## Notes

- All improvements maintain backward compatibility
- Existing components continue to work
- New features are additive, not breaking
- Services are loosely coupled for testability
- Mock data allows parallel development

**Last Updated**: February 9, 2026
