// ===== Profile Service =====
// Handles user profile CRUD operations, coach assignment, and coach exploration.

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './base-api';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  private readonly baseUrl = API_BASE_URL;

  constructor(private http: HttpClient) { }

  /**
   * Fetches the authenticated user's profile from the backend.
   * GET /api/Profile
   */
  GetProfile(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/Profile`);
  }

  /**
   * Updates the user's profile with the provided data.
   * PUT /api/Profile
   * @param dto - Object containing the fields to update (e.g., fullName, bodyWeight).
   */
  UpdateProfile(dto: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/Profile`, dto);
  }

  /**
   * Assigns a coach to the authenticated user.
   * POST /api/Profile/assign-coach
   * @param dto - Object containing the coachId to assign.
   */
  AssignCoach(dto: any): Observable<string> {
    return this.http.post(`${this.baseUrl}/Profile/assign-coach`, dto, { responseType: 'text' });
  }

  /**
   * Fetches a list of available coaches from the backend.
   * GET /api/Profile/explore-coaches
   */
  ExploreCoaches(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/Profile/explore-coaches`);
  }

  /**
   * Upgrades the user's account to Premium.
   * POST /api/Profile/upgrade
   */
  UpgradeToPremium(): Observable<string> {
    return this.http.post(`${this.baseUrl}/Profile/upgrade`, {}, { responseType: 'text' });
  }

  /**
   * Cancels the Premium subscription.
   * POST /api/Profile/downgrade
   */
  CancelPremium(): Observable<string> {
    return this.http.post(`${this.baseUrl}/Profile/downgrade`, {}, { responseType: 'text' });
  }
}
