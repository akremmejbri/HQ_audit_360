import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../shared/components/layout/sidebar/sidebar.component';

@Component({
  selector: 'app-alerts',
  standalone: true,
  imports: [CommonModule, HeaderComponent, SidebarComponent],
  templateUrl: './alerts.component.html',
  styleUrls: ['./alerts.component.scss']
})
export class AlertsComponent {
  alerts = [
    { id: 1, establishment: 'Restaurant Pizza Italia', severity: 'critical', title: 'Contamination croisée détectée', date: '2026-02-08' },
    { id: 2, establishment: 'Boulangerie Artisane', severity: 'warning', title: 'Température de stockage incorrecte', date: '2026-02-07' },
    { id: 3, establishment: 'Café Central', severity: 'info', title: 'Audit de suivi recommandé', date: '2026-02-06' }
  ];

  getSeverityClass(severity: string): string {
    return severity.toLowerCase();
  }
}
