import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Establishment } from '../../../../models';
import { EstablishmentService } from '../../../../services/establishment.service';
import { LoadingSpinnerComponent } from '../../../../components/shared/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-establishment-detail',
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
  establishment: Establishment | null = null;
  isLoading = false;

  constructor(
    private establishmentService: EstablishmentService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadEstablishment();
  }

  loadEstablishment(): void {
    this.isLoading = true;
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.establishmentService.getEstablishment(id)
        .subscribe({
          next: (establishment) => {
            this.establishment = establishment;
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

  edit(): void {
    if (this.establishment) {
      this.router.navigate([`/establishments/${this.establishment.id}/edit`]);
    }
  }

  back(): void {
    this.router.navigate(['/establishments']);
  }
}
