import { Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./modules/dashboard/pages/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'establishments',
    canActivate: [AuthGuard],
    children: [
      {
        path: '',
        loadComponent: () => import('./modules/establishments/pages/establishments.component').then(m => m.EstablishmentsComponent)
      },
      {
        path: 'create',
        loadComponent: () => import('./modules/establishments/pages/establishment-form.component').then(m => m.EstablishmentFormComponent)
      },
      {
        path: ':id/edit',
        loadComponent: () => import('./modules/establishments/pages/establishment-form.component').then(m => m.EstablishmentFormComponent)
      }
    ]
  },
  {
    path: 'diagnostics',
    canActivate: [AuthGuard],
    children: [
      {
        path: '',
        loadComponent: () => import('./modules/diagnostics/pages/diagnostics-list.component').then(m => m.DiagnosticsListComponent)
      },
      {
        path: ':establishmentId/checklist',
        loadComponent: () => import('./modules/diagnostics/pages/diagnostic-checklist.component').then(m => m.DiagnosticChecklistComponent)
      }
    ]
  },
  {
    path: 'criteria',
    loadChildren: () => import('./modules/criteria/criteria.module').then(m => m.CriteriaModule),
    canActivate: [AuthGuard]
  },
  {
    path: 'alerts',
    loadComponent: () => import('./modules/alerts/alerts.component').then(m => m.AlertsComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'reports',
    loadComponent: () => import('./modules/reports/pages/reports.component').then(m => m.ReportsComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'users',
    loadComponent: () => import('./modules/users/pages/users.component').then(m => m.UsersComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'audit-logs',
    loadComponent: () => import('./modules/audit/pages/audit-logs.component').then(m => m.AuditLogsComponent),
    canActivate: [AuthGuard]
  },
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];

