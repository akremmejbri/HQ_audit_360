import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatDialog } from '@angular/material/dialog';
import { Establishment, PaginatedResponse } from '../../../../models';
import { EstablishmentService } from '../../../../services/establishment.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../../components/shared/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-establishment-list',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './list.component.html',
  styleUrl: './list.component.scss'
})
export class ListComponent implements OnInit {
  displayedColumns = ['name', 'type', 'city', 'licenseNumber', 'isActive', 'actions'];
  dataSource = new MatTableDataSource<Establishment>();
  isLoading = false;
  totalCount = 0;
  pageSize = 10;
  pageIndex = 0;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(
    private establishmentService: EstablishmentService,
    private router: Router,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.loadEstablishments();
  }

  loadEstablishments(): void {
    this.isLoading = true;
    this.establishmentService.getEstablishments(this.pageIndex, this.pageSize)
      .subscribe({
        next: (response: PaginatedResponse<Establishment>) => {
          this.dataSource.data = response.items;
          this.totalCount = response.totalCount;
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error loading establishments:', error);
          this.isLoading = false;
        }
      });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadEstablishments();
  }

  createEstablishment(): void {
    this.router.navigate(['/establishments/create']);
  }

  viewEstablishment(id: string): void {
    this.router.navigate([`/establishments/${id}`]);
  }

  editEstablishment(id: string): void {
    this.router.navigate([`/establishments/${id}/edit`]);
  }

  deleteEstablishment(id: string, name: string): void {
    const dialogData: ConfirmDialogData = {
      title: 'Delete Establishment',
      message: `Are you sure you want to delete "${name}"?`,
      confirmText: 'Delete',
      cancelText: 'Cancel',
      isDangerous: true
    };

    this.dialog.open(ConfirmDialogComponent, { data: dialogData })
      .afterClosed()
      .subscribe(result => {
        if (result) {
          this.isLoading = true;
          this.establishmentService.deleteEstablishment(id)
            .subscribe({
              next: () => {
                this.loadEstablishments();
              },
              error: (error) => {
                console.error('Error deleting establishment:', error);
                this.isLoading = false;
              }
            });
        }
      });
  }
}
