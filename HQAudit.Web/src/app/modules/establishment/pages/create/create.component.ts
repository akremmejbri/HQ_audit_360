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
import { CreateEstablishmentRequest, EstablishmentType } from '../../../../models';
import { EstablishmentService } from '../../../../services/establishment.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-establishment-create',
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
  establishmentTypes = Object.values(EstablishmentType);
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private establishmentService: EstablishmentService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.initForm();
  }

  initForm(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      type: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required]],
      address: ['', [Validators.required, Validators.minLength(5)]],
      city: ['', [Validators.required]],
      county: ['', [Validators.required]],
      postalCode: ['', [Validators.required]],
      licenseNumber: ['', [Validators.required]],
      licenseExpiryDate: ['', [Validators.required]]
    });
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    const request: CreateEstablishmentRequest = this.form.value;

    this.establishmentService.createEstablishment(request)
      .subscribe({
        next: (result) => {
          this.router.navigate(['/establishments']);
        },
        error: (error) => {
          console.error('Error creating establishment:', error);
          this.errorMessage = error?.error?.message || 'Failed to create establishment';
          this.isLoading = false;
        }
      });
  }

  cancel(): void {
    this.router.navigate(['/establishments']);
  }

  getFieldError(fieldName: string): string {
    const field = this.form.get(fieldName);
    if (field?.errors?.['required']) return `${fieldName} is required`;
    if (field?.errors?.['minLength']) return `${fieldName} is too short`;
    if (field?.errors?.['email']) return 'Invalid email format';
    return '';
  }
}
