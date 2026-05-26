// ===== Authentication Service =====
// Handles all authentication logic: login, register, token management, and auth state.

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

import { API_BASE_URL } from './base-api';
import {
  LoginDto,
  RegisterDto,
  AuthResponseDto,
} from '../../models/auth.dto';

/** LocalStorage key used to persist the JWT token */
const TOKEN_KEY = 'auth_token';

/** LocalStorage key used to persist user details */
const USER_KEY = 'auth_user';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly authUrl = `${API_BASE_URL}/Auth`;

  constructor(
    private http: HttpClient,
    private router: Router
  ) {}

  // ===== API Methods =====

  /**
   * Sends a login request to the backend.
   * On success, persists the JWT token and user details to localStorage.
   */
  login(dto: LoginDto): Observable<AuthResponseDto> {
    return this.http
      .post<AuthResponseDto>(`${this.authUrl}/login`, dto)
      .pipe(tap((response) => this.handleAuthResponse(response)));
  }

  /**
   * Sends a registration request to the backend.
   * On success, persists the JWT token and user details to localStorage.
   */
  register(dto: RegisterDto): Observable<AuthResponseDto> {
    return this.http
      .post<AuthResponseDto>(`${this.authUrl}/register`, dto)
      .pipe(tap((response) => this.handleAuthResponse(response)));
  }

  // ===== Token Management =====

  /**
   * Saves the JWT token to localStorage.
   */
  saveToken(token: string): void {
    localStorage.setItem(TOKEN_KEY, token);
  }

  /**
   * Retrieves the JWT token from localStorage.
   * Returns null if no token is stored.
   */
  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  /**
   * Retrieves the stored user details from localStorage.
   * Returns null if no user data is found.
   */
  getUser(): AuthResponseDto | null {
    const user = localStorage.getItem(USER_KEY);
    return user ? JSON.parse(user) : null;
  }

  /**
   * Checks if the user is currently authenticated.
   * Validates both the existence and expiration of the token.
   */
  isAuthenticated(): boolean {
    const token = this.getToken();
    if (!token) {
      return false;
    }

    // Decode the token and check if it's expired
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      const expirationDate = new Date(payload.exp * 1000);
      return expirationDate > new Date();
    } catch {
      return false;
    }
  }

  /**
   * Decodes the JWT and checks if the user has the "Coach" role.
   * Handles both the standard 'role' claim and the ASP.NET Core URI claim key.
   */
  IsUserCoach(): boolean {
    const token = this.getToken();
    if (!token) return false;

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));

      // ASP.NET Core may use the full URI key or the short 'role' key
      const roleClaim =
        payload['role'] ||
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      if (!roleClaim) return false;

      // Role claim can be a single string or an array of strings
      if (Array.isArray(roleClaim)) {
        return roleClaim.includes('Coach');
      }
      return roleClaim === 'Coach';
    } catch {
      return false;
    }
  }

  /**
   * Logs the user out by clearing all auth data from localStorage
   * and navigating to the login page.
   */
  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this.router.navigate(['/login']);
  }

  // ===== Private Helpers =====

  /**
   * Processes the authentication response by saving token and user info.
   */
  private handleAuthResponse(response: AuthResponseDto): void {
    this.saveToken(response.token);
    localStorage.setItem(USER_KEY, JSON.stringify(response));
  }
}
