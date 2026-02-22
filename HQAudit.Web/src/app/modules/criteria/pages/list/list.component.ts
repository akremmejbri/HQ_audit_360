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
import { Criterion, PaginatedResponse } from '../../../../models';
import { CriteriaService } from '../../../../services/criteria.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../../components/shared/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-criteria-list',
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
  displayedColumns = ['code', 'name', 'category', 'weight', 'isActive', 'actions'];
  dataSource = new MatTableDataSource<Criterion>();
  isLoading = false;
  totalCount = 0;
  pageSize = 10;
  pageIndex = 0;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(
    private criteriaService: CriteriaService,
    private router: Router,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.loadCriteria();
  }

  loadCriteria(): void {
    this.isLoading = true;
    this.criteriaService.getCriteria(this.pageIndex, this.pageSize)
      .subscribe({
        next: (response: PaginatedResponse<Criterion>) => {
          this.dataSource.data = response.items;
          this.totalCount = response.totalCount;
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error loading criteria:', error);
          this.isLoading = false;
        }
      });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadCriteria();
  }

  createCriterion(): void {
    this.router.navigate(['/criteria/create']);
  }

  viewCriterion(id: string): void {
    this.router.navigate([`/criteria/${id}`]);
  }

  editCriterion(id: string): void {
    this.router.navigate([`/criteria/${id}/edit`]);
  }

  deleteCriterion(id: string, name: string): void {
    const dialogData: ConfirmDialogData = {
      title: 'Delete Criterion',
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
          this.criteriaService.deleteCriterion(id)
            .subscribe({
              next: () => {
                this.loadCriteria();
              },
              error: (error) => {
                console.error('Error deleting criterion:', error);
                this.isLoading = false;
              }
            });
        }
      });
  }
}
