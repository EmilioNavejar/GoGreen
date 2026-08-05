import { CommonModule } from '@angular/common';
import { Component, Input, HostListener, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../security/auth.service';
import { ThemeService } from '../../../services/theme.service';

@Component({
  selector: 'app-header',
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent {

  private authService = inject(AuthService);
  private router = inject(Router);
  private themeService = inject(ThemeService);

  get userName(): string {
    return this.authService.getUserName() || 'Usuario';
  }

  get userRole(): string {
    return this.authService.getRole() || 'Staff';
  }

  get canManageCash(): boolean {
    return this.userRole === 'Admin' || this.userRole === 'Cashier';
  }

  get isAdmin(): boolean {
    return this.userRole === 'Admin';
  }


  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }


  isAdminMenuOpen: boolean = false;

  @Input()
  showSearch: boolean = true;

  @Input()
  title: string = '';
  @Input()
  subtitle: string = '';

  @Input()
  showLogout: boolean = false;

  toggleAdminMenu() {
    this.isAdminMenuOpen = !this.isAdminMenuOpen;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const target = event.target as HTMLElement;
    if (!target.closest('#admin-menu')) {
      this.isAdminMenuOpen = false;
    }
  }

  toggleTheme() {
    this.themeService.toggleTheme();
  }

  get isDarkMode() {
    return this.themeService.isDarkMode;
  }

}
