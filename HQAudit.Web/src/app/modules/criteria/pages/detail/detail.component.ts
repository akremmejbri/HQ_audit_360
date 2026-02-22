import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Criterion } from '../../../../models';
import { CriteriaService } from '../../../../services/criteria.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-criteria-detail',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './detail.component.html',
  styleUrl: './detail.component.scss'
})
export class DetailComponent implements OnInit {
  criterion: Criterion | null = null;
  isLoading = false;

  constructor(
    private criteriaService: CriteriaService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadCriterion();
  }

  loadCriterion(): void {
    this.isLoading = true;
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.criteriaService.getCriterion(id)
        .subscribe({
          next: (criterion) => {
            this.criterion = criterion;
            this.isLoading = false;
          },
          error: () => {
            this.router.navigate(['/criteria']);
          }
        });
    }
  }

  back(): void {
    this.router.navigate(['/criteria']);
  }
}
