import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { Diagnostic } from '../../../../models';
import { DiagnosticService } from '../../../../services/diagnostic.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-diagnostic-detail',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './detail.component.html',
  styleUrl: './detail.component.scss'
})
export class DetailComponent implements OnInit {
  diagnostic: Diagnostic | null = null;
  isLoading = false;
  displayedColumns = ['criterionCode', 'score', 'isConforming', 'observations'];

  constructor(
    private diagnosticService: DiagnosticService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadDiagnostic();
  }

  loadDiagnostic(): void {
    this.isLoading = true;
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.diagnosticService.getDiagnostic(id)
        .subscribe({
          next: (diagnostic) => {
            this.diagnostic = diagnostic;
            this.isLoading = false;
          },
          error: (error) => {
            console.error('Error loading diagnostic:', error);
            this.isLoading = false;
            this.router.navigate(['/diagnostics']);
          }
        });
    }
  }

  generateReport(): void {
    if (this.diagnostic) {
      this.diagnosticService.generateReport(this.diagnostic.id)
        .subscribe({
          next: (blob) => {
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = `diagnostic-${this.diagnostic?.id}.pdf`;
            link.click();
          },
          error: (error) => {
            console.error('Error generating report:', error);
          }
        });
    }
  }

  back(): void {
    this.router.navigate(['/diagnostics']);
  }
}
