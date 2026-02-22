import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatGridListModule } from '@angular/material/grid-list';
import { AlertService } from '../../services/alert.service';
import { AuthService } from '../../services/auth.service';
import { AlertStats } from '../../models';
import { LoadingSpinnerComponent } from '../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatGridListModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  isLoading = false;
  alertStats: AlertStats | null = null;
  currentUser: any = null;

  constructor(
    private alertService: AlertService,
    private authService: AuthService,
    private router: Router
  ) {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  ngOnInit(): void {
    this.loadAlertStats();
  }

  loadAlertStats(): void {
    this.isLoading = true;
    this.alertService.getAlertStats()
      .subscribe({
        next: (stats) => {
          this.alertStats = stats;
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error loading alert stats:', error);
          this.isLoading = false;
        }
      });
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }
}
