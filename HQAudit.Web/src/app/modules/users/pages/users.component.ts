import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../../shared/components/layout/header/header.component';
import { SidebarComponent } from '../../../shared/components/layout/sidebar/sidebar.component';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule, HeaderComponent, SidebarComponent],
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.scss']
})
export class UsersComponent {
  users = [
    { id: 1, name: 'Jean Dupont', email: 'jean@example.com', role: 'Inspector', status: 'Actif' },
    { id: 2, name: 'Marie Martin', email: 'marie@example.com', role: 'Manager', status: 'Actif' },
    { id: 3, name: 'Pierre Durand', email: 'pierre@example.com', role: 'Inspector', status: 'Inactif' }
  ];

  getStatusClass(status: string): string {
    return status.toLowerCase();
  }
}
