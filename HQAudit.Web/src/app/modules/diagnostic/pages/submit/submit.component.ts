import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Diagnostic } from '../../../../models';
import { DiagnosticService } from '../../../../services/diagnostic.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-diagnostic-submit',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './submit.component.html',
  styleUrl: './submit.component.scss'
})
export class SubmitComponent implements OnInit {
  diagnostic: Diagnostic | null = null;
  isLoading = false;
  isSubmitting = false;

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
          error: () => {
            this.router.navigate(['/diagnostics']);
          }
        });
    }
  }

  submitDiagnostic(): void {
    if (this.diagnostic) {
      this.isSubmitting = true;
      this.diagnosticService.submitDiagnostic(this.diagnostic.id)
        .subscribe({
          next: () => {
            this.router.navigate(['/diagnostics']);
          },
          error: (error) => {
            console.error('Error submitting diagnostic:', error);
            this.isSubmitting = false;
          }
        });
    }
  }

  cancel(): void {
    this.router.navigate(['/diagnostics']);
  }
}
