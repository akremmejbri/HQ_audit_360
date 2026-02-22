import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';
import { DiagnosticService, Diagnostic, DiagnosticCriteria } from '../../../core/services/diagnostic.service';
import { EstablishmentService, Establishment } from '../../../core/services/establishment.service';

@Component({
  selector: 'app-diagnostic-checklist',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, HeaderComponent, SidebarComponent],
  templateUrl: './diagnostic-checklist.component.html',
  styleUrls: ['./diagnostic-checklist.component.scss']
})
export class DiagnosticChecklistComponent implements OnInit, OnDestroy {
  form!: FormGroup;
  loading = false;
  saving = false;
  error: string | null = null;
  establishmentId: string | null = null;
  establishment: Establishment | null = null;
  currentScore = 0;
  maxScore = 0;
  scorePercentage = 0;
  isEditMode = false;
  diagnosticId: string | null = null;

  // Mock criteria items for demonstration
  mockCriteria = [
    { id: '1', category: 'Hygiène', title: 'Propreté des locaux', compliant: false, observations: '' },
    { id: '2', category: 'Hygiène', title: 'Propreté du personnel', compliant: false, observations: '' },
    { id: '3', category: 'Hygiène', title: 'Lavage des mains', compliant: false, observations: '' },
    { id: '4', category: 'Conservation', title: 'Température du réfrigérateur', compliant: false, observations: '' },
    { id: '5', category: 'Conservation', title: 'Congélateur fonctionnel', compliant: false, observations: '' },
    { id: '6', category: 'Conservation', title: 'Séparation produits', compliant: false, observations: '' },
    { id: '7', category: 'Manipulation', title: 'Gants utilisés correctement', compliant: false, observations: '' },
    { id: '8', category: 'Manipulation', title: 'Outils sanitaires', compliant: false, observations: '' },
    { id: '9', category: 'Documentation', title: 'Traçabilité présente', compliant: false, observations: '' },
    { id: '10', category: 'Documentation', title: 'Formation HACCP', compliant: false, observations: '' }
  ];

  categories = ['Hygiène', 'Conservation', 'Manipulation', 'Documentation'];
  criteriaByIndex: Map<string, number> = new Map();

  private destroy$ = new Subject<void>();

  constructor(
    private fb: FormBuilder,
    private diagnosticService: DiagnosticService,
    private establishmentService: EstablishmentService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.establishmentId = this.route.snapshot.paramMap.get('establishmentId');
    this.diagnosticId = this.route.snapshot.paramMap.get('diagnosticId');

    if (this.establishmentId) {
      this.loadEstablishment();
    }

    this.initializeForm();
    this.calculateScore();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  initializeForm(): void {
    const criteriaArray = this.mockCriteria.map(c =>
      this.fb.group({
        id: [c.id],
        category: [c.category],
        title: [c.title],
        compliant: [c.compliant],
        observations: ['']
      })
    );

    this.form = this.fb.group({
      establishmentId: [this.establishmentId, Validators.required],
      notes: [''],
      criteria: this.fb.array(criteriaArray)
    });

    // Build index map for quick lookups
    this.mockCriteria.forEach((criterion, index) => {
      this.criteriaByIndex.set(criterion.id, index);
    });

    // Subscribe to changes for real-time scoring
    this.getCriteriaArray().valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.calculateScore());
  }

  loadEstablishment(): void {
    if (!this.establishmentId) return;

    this.establishmentService.getById(this.establishmentId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.establishment = response.data as Establishment;
        },
        error: (err) => {
          this.error = err.error?.message || 'Failed to load establishment';
        }
      });
  }

  getCriteriaArray(): FormArray {
    return this.form.get('criteria') as FormArray;
  }

  calculateScore(): void {
    const criteria = this.getCriteriaArray().getRawValue();
    this.maxScore = criteria.length;
    this.currentScore = criteria.filter((c: any) => c.compliant).length;
    this.scorePercentage = Math.round((this.currentScore / this.maxScore) * 100);
  }

  toggleCriteria(criterionId: string): void {
    const index = this.criteriaByIndex.get(criterionId);
    if (index !== undefined) {
      const control = this.getCriteriaArray().at(index).get('compliant');
      if (control) {
        control.setValue(!control.value);
      }
    }
  }

  getCriteriaByCategory(category: string): any[] {
    return this.mockCriteria.filter((c: any) => c.category === category);
  }

  getCriteriaIndex(criterionId: string): number {
    const index = this.criteriaByIndex.get(criterionId);
    return index !== undefined ? index : -1;
  }

  getScoreColor(): string {
    if (this.scorePercentage >= 85) return '#4caf50';
    if (this.scorePercentage >= 70) return '#ff9800';
    return '#f44336';
  }

  getScoreStatus(): string {
    if (this.scorePercentage >= 85) return 'Approuvé';
    if (this.scorePercentage >= 70) return 'À améliorer';
    return 'Critique';
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.error = 'Veuillez remplir tous les champs obligatoires';
      return;
    }

    this.saving = true;
    this.error = null;

    const payload = {
      establishmentId: this.form.get('establishmentId')?.value,
      criteria: this.getCriteriaArray().getRawValue(),
      notes: this.form.get('notes')?.value,
      score: this.scorePercentage
    };

    const request = this.isEditMode
      ? this.diagnosticService.update(this.diagnosticId!, payload)
      : this.diagnosticService.create(payload);

    request
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.saving = false;
          this.router.navigate(['/diagnostics']);
        },
        error: (err: any) => {
          this.error = err.error?.message || 'Une erreur est survenue';
          this.saving = false;
        }
      });
  }

  submitDiagnostic(): void {
    if (!this.diagnosticId) {
      this.error = 'ID de diagnostic invalide';
      return;
    }

    this.saving = true;
    this.diagnosticService.submit(this.diagnosticId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.saving = false;
          this.router.navigate(['/diagnostics']);
        },
        error: (err: any) => {
          this.error = err.error?.message || 'Failed to submit diagnostic';
          this.saving = false;
        }
      });
  }

  goBack(): void {
    this.router.navigate(['/establishments']);
  }
}
