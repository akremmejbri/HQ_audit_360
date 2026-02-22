import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, HeaderComponent, SidebarComponent],
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.scss']
})
export class ReportsComponent {
  reports = [
    { id: 1, title: 'Rapport de Conformité Q1 2026', type: 'Conformité', date: '2026-02-08', establishments: 45 },
    { id: 2, title: 'Analyse Tendances - Janvier', type: 'Tendances', date: '2026-02-01', establishments: 45 },
    { id: 3, title: 'Statistiques Globales', type: 'Statistiques', date: '2026-01-31', establishments: 45 }
  ];
}
