import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from '../../../../services/auth.service';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
  roles: string[];
  children?: MenuItem[];
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss']
})
export class SidebarComponent implements OnInit {
  currentUser: any;
  isOpen = true;
  menuItems: MenuItem[] = [
    {
      label: 'Tableau de Bord',
      icon: '📊',
      route: '/dashboard',
      roles: ['Admin', 'Inspector', 'Manager']
    },
    {
      label: 'Établissements',
      icon: '🏢',
      route: '/establishments',
      roles: ['Admin', 'Inspector', 'Manager']
    },
    {
      label: 'Diagnostics',
      icon: '🔍',
      route: '/diagnostics',
      roles: ['Admin', 'Inspector', 'Manager']
    },
    {
      label: 'Critères',
      icon: '📋',
      route: '/criteria',
      roles: ['Admin', 'Inspector']
    },
    {
      label: 'Alertes',
      icon: '⚠️',
      route: '/alerts',
      roles: ['Admin', 'Inspector', 'Manager']
    },
    {
      label: 'Rapports',
      icon: '📈',
      route: '/reports',
      roles: ['Admin', 'Inspector', 'Manager']
    },
    {
      label: 'Utilisateurs',
      icon: '👥',
      route: '/users',
      roles: ['Admin']
    },
    {
      label: 'Journal d\'Audit',
      icon: '📔',
      route: '/audit-logs',
      roles: ['Admin']
    }
  ];

  visibleMenuItems: MenuItem[] = [];

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      this.updateVisibleMenuItems();
    });
  }

  updateVisibleMenuItems(): void {
    const userRole = this.currentUser?.role || 'User';
    this.visibleMenuItems = this.menuItems.filter(item =>
      item.roles.includes(userRole)
    );
  }

  toggleSidebar(): void {
    this.isOpen = !this.isOpen;
  }

  isActive(route: string): boolean {
    return this.router.url.startsWith(route);
  }
}
