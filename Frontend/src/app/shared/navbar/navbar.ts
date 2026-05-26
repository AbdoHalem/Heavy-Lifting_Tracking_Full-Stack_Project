// ===== Shared Navbar Component =====
// Responsive navigation bar with auth-aware visibility and role-based links.

import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, Router } from '@angular/router';

import { AuthService } from '../../core/services/auth';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {
  /** Whether the mobile menu is currently collapsed */
  isMenuCollapsed = true;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  // ===== Computed Properties =====

  /** Returns true if the user has a valid, non-expired token */
  get isLoggedIn(): boolean {
    return this.authService.isAuthenticated();
  }

  /** Returns the current user's display name */
  get userName(): string {
    const user = this.authService.getUser();
    return user?.fullName ?? '';
  }

  /** Returns true if the authenticated user has the "Coach" role in their JWT */
  get isCoach(): boolean {
    return this.authService.IsUserCoach();
  }

  // ===== Actions =====

  /** Clears the token, navigates to login, and collapses the menu */
  Logout(): void {
    this.authService.logout();
    this.isMenuCollapsed = true;
  }

  /** Toggles the mobile hamburger menu */
  ToggleMenu(): void {
    this.isMenuCollapsed = !this.isMenuCollapsed;
  }

  /** Collapses the menu when a link is clicked (mobile UX) */
  CollapseMenu(): void {
    this.isMenuCollapsed = true;
  }
}
