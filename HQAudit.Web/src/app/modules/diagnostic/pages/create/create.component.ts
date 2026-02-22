import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';
import { CreateDiagnosticRequest } from '../../../../models';
import { EstablishmentService } from '../../../../services/establishment.service';
import { DiagnosticService } from '../../../../services/diagnostic.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-diagnostic-create',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatIconModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './create.component.html',
  styleUrl: './create.component.scss'
})
export class CreateComponent implements OnInit {
  form!: FormGroup;
  isLoading = false;
  errorMessage = '';
  establishments: any[] = [];

  constructor(
    private fb: FormBuilder,
    private establishmentService: EstablishmentService,
    private diagnosticService: DiagnosticService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.initForm();
    this.loadEstablishments();
  }

  initForm(): void {
    this.form = this.fb.group({
      establishmentId: ['', Validators.required],
      inspectionDate: ['', Validators.required],
      notes: ['']
    });
  }

  loadEstablishments(): void {
    this.establishmentService.getEstablishments(0, 100)
      .subscribe({
        next: (response) => {
          this.establishments = response.items;
        },
        error: (error) => {
          console.error('Error loading establishments:', error);
        }
      });
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    const request: CreateDiagnosticRequest = this.form.value;

    this.diagnosticService.createDiagnostic(request)
      .subscribe({
        next: (result) => {
          this.router.navigate(['/diagnostics', result.id]);
        },
        error: (error) => {
          console.error('Error creating diagnostic:', error);
          this.errorMessage = error?.error?.message || 'Failed to create diagnostic';
          this.isLoading = false;
        }
      });
  }

  cancel(): void {
    this.router.navigate(['/diagnostics']);
  }
}
