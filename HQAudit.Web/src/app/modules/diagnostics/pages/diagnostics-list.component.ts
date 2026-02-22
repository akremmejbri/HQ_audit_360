import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';
import { DiagnosticService, Diagnostic, DiagnosticResponse } from '../../../core/services/diagnostic.service';

@Component({
  selector: 'app-diagnostics-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HeaderComponent, SidebarComponent],
  templateUrl: './diagnostics-list.component.html',
  styleUrls: ['./diagnostics-list.component.scss']
})
export class DiagnosticsListComponent implements OnInit, OnDestroy {
  diagnostics: Diagnostic[] = [];
  filteredDiagnostics: Diagnostic[] = [];
  loading = false;
  error: string | null = null;
  searchQuery = '';
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;

  private destroy$ = new Subject<void>();

  constructor(
    private diagnosticService: DiagnosticService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadDiagnostics();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadDiagnostics(): void {
    this.loading = true;
    this.error = null;

    this.diagnosticService.getAll()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response: DiagnosticResponse) => {
          if (Array.isArray(response.data)) {
            this.diagnostics = response.data;
            this.filteredDiagnostics = response.data;
            this.totalItems = response.data.length;
          }
          this.loading = false;
        },
        error: (err: any) => {
          this.error = err.error?.message || 'Failed to load diagnostics';
          console.error('Error:', err);
          this.loading = false;
        }
      });
  }

  onSearch(): void {
    if (this.searchQuery.trim() === '') {
      this.filteredDiagnostics = this.diagnostics;
    } else {
      const query = this.searchQuery.toLowerCase();
      this.filteredDiagnostics = this.diagnostics.filter(d =>
        d.establishmentName?.toLowerCase().includes(query) ||
        d.auditorName?.toLowerCase().includes(query) ||
        d.status?.toLowerCase().includes(query)
      );
    }
  }

  viewDiagnostic(id: string): void {
    this.router.navigate(['/diagnostics', id, 'view']);
  }

  editDiagnostic(id: string): void {
    this.router.navigate(['/diagnostics', id, 'edit']);
  }

  deleteDiagnostic(id: string): void {
    if (confirm('Are you sure you want to delete this diagnostic?')) {
      this.diagnosticService.delete(id)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.loadDiagnostics();
          },
          error: (err: any) => {
            this.error = err.error?.message || 'Failed to delete diagnostic';
          }
        });
    }
  }

  createNew(): void {
    this.router.navigate(['/establishments']);
  }

  getScoreColor(score: number | undefined): string {
    if (!score) return '#999';
    if (score >= 85) return '#4caf50';
    if (score >= 70) return '#ff9800';
    return '#f44336';
  }

  get paginatedDiagnostics(): Diagnostic[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.filteredDiagnostics.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.filteredDiagnostics.length / this.pageSize);
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }
}
