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
import { Diagnostic, PaginatedResponse } from '../../../../models';
import { DiagnosticService } from '../../../../services/diagnostic.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';
import { ConfirmDialogComponent, ConfirmDialogData } from '../../../../components/shared/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-diagnostic-list',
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
  displayedColumns = ['inspectionDate', 'status', 'totalScore', 'completionDate', 'actions'];
  dataSource = new MatTableDataSource<Diagnostic>();
  isLoading = false;
  totalCount = 0;
  pageSize = 10;
  pageIndex = 0;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(
    private diagnosticService: DiagnosticService,
    private router: Router,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.loadDiagnostics();
  }

  loadDiagnostics(): void {
    this.isLoading = true;
    this.diagnosticService.getDiagnostics(this.pageIndex, this.pageSize)
      .subscribe({
        next: (response: PaginatedResponse<Diagnostic>) => {
          this.dataSource.data = response.items;
          this.totalCount = response.totalCount;
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error loading diagnostics:', error);
          this.isLoading = false;
        }
      });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadDiagnostics();
  }

  createDiagnostic(): void {
    this.router.navigate(['/diagnostics/create']);
  }

  viewDiagnostic(id: string): void {
    this.router.navigate([`/diagnostics/${id}`]);
  }

  submitDiagnostic(id: string): void {
    this.isLoading = true;
    this.diagnosticService.submitDiagnostic(id)
      .subscribe({
        next: () => {
          this.loadDiagnostics();
        },
        error: (error) => {
          console.error('Error submitting diagnostic:', error);
          this.isLoading = false;
        }
      });
  }

  deleteDiagnostic(id: string): void {
    const dialogData: ConfirmDialogData = {
      title: 'Delete Diagnostic',
      message: 'Are you sure you want to delete this diagnostic?',
      confirmText: 'Delete',
      cancelText: 'Cancel',
      isDangerous: true
    };

    this.dialog.open(ConfirmDialogComponent, { data: dialogData })
      .afterClosed()
      .subscribe(result => {
        if (result) {
          this.isLoading = true;
          this.diagnosticService.deleteDiagnostic(id)
            .subscribe({
              next: () => {
                this.loadDiagnostics();
              },
              error: (error) => {
                console.error('Error deleting diagnostic:', error);
                this.isLoading = false;
              }
            });
        }
      });
  }
}
