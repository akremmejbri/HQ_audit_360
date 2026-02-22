import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { CreateCriterionRequest } from '../../../../models';
import { CriteriaService } from '../../../../services/criteria.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-criteria-create',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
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

  constructor(
    private fb: FormBuilder,
    private criteriaService: CriteriaService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.initForm();
  }

  initForm(): void {
    this.form = this.fb.group({
      code: ['', [Validators.required, Validators.minLength(3)]],
      name: ['', [Validators.required, Validators.minLength(3)]],
      description: ['', [Validators.required, Validators.minLength(10)]],
      category: ['', Validators.required],
      weight: [1, [Validators.required, Validators.min(1), Validators.max(10)]],
      minScore: [0, [Validators.required, Validators.min(0)]],
      maxScore: [100, [Validators.required, Validators.max(100)]]
    });
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    const request: CreateCriterionRequest = this.form.value;

    this.criteriaService.createCriterion(request)
      .subscribe({
        next: () => {
          this.router.navigate(['/criteria']);
        },
        error: (error) => {
          console.error('Error creating criterion:', error);
          this.errorMessage = error?.error?.message || 'Failed to create criterion';
          this.isLoading = false;
        }
      });
  }

  cancel(): void {
    this.router.navigate(['/criteria']);
  }

  getFieldError(fieldName: string): string {
    const field = this.form.get(fieldName);
    if (field?.errors?.['required']) return `${fieldName} is required`;
    if (field?.errors?.['minLength']) return `${fieldName} is too short`;
    if (field?.errors?.['min']) return `${fieldName} must be greater than minimum`;
    if (field?.errors?.['max']) return `${fieldName} must be less than maximum`;
    return '';
  }
}
