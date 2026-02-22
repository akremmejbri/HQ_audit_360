import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';
import { EstablishmentService, Establishment, EstablishmentResponse } from '../../../core/services/establishment.service';

@Component({
  selector: 'app-establishments',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, HeaderComponent, SidebarComponent],
  templateUrl: './establishments.component.html',
  styleUrls: ['./establishments.component.scss']
})
export class EstablishmentsComponent implements OnInit, OnDestroy {
  establishments: Establishment[] = [];
  filteredEstablishments: Establishment[] = [];
  loading = false;
  error: string | null = null;
  searchQuery = '';
  currentPage = 1;
  pageSize = 10;
  totalItems = 0;

  private destroy$ = new Subject<void>();

  constructor(
    private establishmentService: EstablishmentService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadEstablishments();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadEstablishments(): void {
    this.loading = true;
    this.error = null;

    this.establishmentService.getAll()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response: EstablishmentResponse) => {
          if (Array.isArray(response.data)) {
            this.establishments = response.data;
            this.filteredEstablishments = response.data;
            this.totalItems = response.data.length;
          }
          this.loading = false;
        },
        error: (err) => {
          this.error = err.error?.message || 'Failed to load establishments';
          this.loading = false;
        }
      });
  }

  onSearch(): void {
    if (this.searchQuery.trim() === '') {
      this.filteredEstablishments = this.establishments;
    } else {
      const query = this.searchQuery.toLowerCase();
      this.filteredEstablishments = this.establishments.filter(e =>
        e.name.toLowerCase().includes(query) ||
        (e.city && e.city.toLowerCase().includes(query)) ||
        (e.address?.city && e.address.city.toLowerCase().includes(query)) ||
        (e.email && e.email.toLowerCase().includes(query))
      );
    }
  }

  viewEstablishment(id: string): void {
    this.router.navigate(['/establishments', id]);
  }

  editEstablishment(id: string): void {
    this.router.navigate(['/establishments', id, 'edit']);
  }

  deleteEstablishment(id: string): void {
    if (confirm('Are you sure you want to delete this establishment?')) {
      this.establishmentService.delete(id)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.loadEstablishments();
          },
          error: (err) => {
            this.error = err.error?.message || 'Failed to delete establishment';
          }
        });
    }
  }

  createNew(): void {
    this.router.navigate(['/establishments/create']);
  }

  get paginatedEstablishments(): Establishment[] {
    const start = (this.currentPage - 1) * this.pageSize;
    return this.filteredEstablishments.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.filteredEstablishments.length / this.pageSize);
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
