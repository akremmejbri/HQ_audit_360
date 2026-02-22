import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { UpdateEstablishmentRequest, EstablishmentType } from '../../../../models';
import { EstablishmentService } from '../../../../services/establishment.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-establishment-edit',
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
    MatCheckboxModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './edit.component.html',
  styleUrl: './edit.component.scss'
})
export class EditComponent implements OnInit {
  form!: FormGroup;
  isLoading = false;
  isSaving = false;
  establishmentTypes = Object.values(EstablishmentType);
  errorMessage = '';
  establishmentId = '';

  constructor(
    private fb: FormBuilder,
    private establishmentService: EstablishmentService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.initForm();
    this.loadEstablishment();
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
      licenseExpiryDate: ['', [Validators.required]],
      isActive: [true]
    });
  }

  loadEstablishment(): void {
    this.isLoading = true;
    this.establishmentId = this.route.snapshot.paramMap.get('id') || '';
    if (this.establishmentId) {
      this.establishmentService.getEstablishment(this.establishmentId)
        .subscribe({
          next: (establishment) => {
            this.form.patchValue(establishment);
            this.isLoading = false;
          },
          error: (error) => {
            console.error('Error loading establishment:', error);
            this.isLoading = false;
            this.router.navigate(['/establishments']);
          }
        });
    }
  }

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    const request: UpdateEstablishmentRequest = this.form.value;

    this.establishmentService.updateEstablishment(this.establishmentId, request)
      .subscribe({
        next: () => {
          this.router.navigate(['/establishments']);
        },
        error: (error) => {
          console.error('Error updating establishment:', error);
          this.errorMessage = error?.error?.message || 'Failed to update establishment';
          this.isSaving = false;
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
