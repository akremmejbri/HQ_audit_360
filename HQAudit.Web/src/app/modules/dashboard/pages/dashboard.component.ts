import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, HeaderComponent, SidebarComponent],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  currentUser: any;
  stats = {
    totalEstablishments: 0,
    compliantEstablishments: 0,
    pendingAlerts: 0,
    averageScore: 0
  };

  recentDiagnostics: any[] = [
    { id: 1, establishment: 'Restaurant Pizza Italia', date: '2026-02-08', score: 85, status: 'Approuvé' },
    { id: 2, establishment: 'Boulangerie Artisane', date: '2026-02-07', score: 72, status: 'À améliorer' },
    { id: 3, establishment: 'Café Central', date: '2026-02-06', score: 92, status: 'Approuvé' }
  ];

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
    // TODO: Charger les données réelles depuis le service
  }

  getScoreColor(score: number): string {
    if (score >= 85) return '#4caf50';
    if (score >= 70) return '#ff9800';
    return '#f44336';
  }

  getStatusClass(status: string): string {
    return status.toLowerCase().replace(/\s+/g, '-');
  }
}
