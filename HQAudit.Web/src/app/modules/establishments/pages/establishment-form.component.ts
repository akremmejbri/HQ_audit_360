import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';
import { EstablishmentService, Establishment } from '../../../core/services/establishment.service';

@Component({
  selector: 'app-establishment-form',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, HeaderComponent, SidebarComponent],
  templateUrl: './establishment-form.component.html',
  styleUrls: ['./establishment-form.component.scss']
})
export class EstablishmentFormComponent implements OnInit, OnDestroy {
  form!: FormGroup;
  loading = false;
  saving = false;
  error: string | null = null;
  isEditMode = false;
  establishmentId: string | null = null;

  private destroy$ = new Subject<void>();

  establishmentTypes = [
    'Restaurant',
    'Café',
    'Boulangerie',
    'Boucherie',
    'Poissonnerie',
    'Épicerie',
    'Cantine',
    'Hôtel',
    'Autre'
  ];

  constructor(
    private fb: FormBuilder,
    private establishmentService: EstablishmentService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.initializeForm();
    this.checkEditMode();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  initializeForm(): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      type: ['', Validators.required],
      street: ['', Validators.required],
      city: ['', Validators.required],
      postalCode: ['', Validators.required],
      country: ['France', Validators.required],
      phone: ['', [Validators.required, Validators.pattern(/^[0-9\s\-\+\(\)]+$/)]],
      email: ['', [Validators.required, Validators.email]],
      licenseNumber: ['', Validators.required],
      managerId: ['']
    });
  }

  checkEditMode(): void {
    this.establishmentId = this.route.snapshot.paramMap.get('id');
    if (this.establishmentId) {
      this.isEditMode = true;
      this.loadEstablishment();
    }
  }

  loadEstablishment(): void {
    if (!this.establishmentId) return;

    this.loading = true;
    this.establishmentService.getById(this.establishmentId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          const establishment = response.data as Establishment;
          this.form.patchValue({
            name: establishment.name,
            type: establishment.type,
            street: establishment.street || establishment.address?.street,
            city: establishment.city || establishment.address?.city,
            postalCode: establishment.address?.postalCode,
            country: establishment.address?.country,
            phone: establishment.phone,
            email: establishment.email,
            licenseNumber: establishment.licenseNumber,
            managerId: establishment.managerId
          });
          this.loading = false;
        },
        error: (err) => {
          this.error = err.error?.message || 'Failed to load establishment';
          this.loading = false;
        }
      });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.error = 'Veuillez remplir tous les champs obligatoires';
      return;
    }

    this.saving = true;
    this.error = null;

    const payload = {
      ...this.form.value,
      street: this.form.get('street')?.value,
      city: this.form.get('city')?.value,
      postalCode: this.form.get('postalCode')?.value,
      country: this.form.get('country')?.value
    };

    const request = this.isEditMode
      ? this.establishmentService.update(this.establishmentId!, payload)
      : this.establishmentService.create(payload);

    request
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.saving = false;
          this.router.navigate(['/establishments']);
        },
        error: (err) => {
          this.error = err.error?.message || 'Une erreur est survenue';
          this.saving = false;
        }
      });
  }

  goBack(): void {
    this.router.navigate(['/establishments']);
  }

  getFieldError(fieldName: string): string {
    const field = this.form.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'Ce champ est obligatoire';
      if (field.errors['minlength']) return `Minimum ${field.errors['minlength'].requiredLength} caractères`;
      if (field.errors['email']) return 'Email invalide';
      if (field.errors['pattern']) return 'Format invalide';
    }
    return '';
  }
}
