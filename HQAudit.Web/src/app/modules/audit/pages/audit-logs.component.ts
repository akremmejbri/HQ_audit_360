import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule, HeaderComponent, SidebarComponent],
  templateUrl: './audit-logs.component.html',
  styleUrls: ['./audit-logs.component.scss']
})
export class AuditLogsComponent {
  logs = [
    { id: 1, user: 'Jean Dupont', action: 'Audit créé', target: 'Restaurant Pizza Italia', date: '2026-02-08 14:30' },
    { id: 2, user: 'Marie Martin', action: 'Alerte résolue', target: 'Boulangerie Artisane', date: '2026-02-08 13:15' },
    { id: 3, user: 'Admin User', action: 'Utilisateur créé', target: 'Pierre Durand', date: '2026-02-07 10:00' }
  ];
}
