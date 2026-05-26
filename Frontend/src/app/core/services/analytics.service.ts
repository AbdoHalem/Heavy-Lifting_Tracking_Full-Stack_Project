// ===== Analytics Service =====
// Fetches analytics data from the backend for dashboard charts and stats.
// NOTE: Workout CRUD operations live in WorkoutService (SRP).

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './base-api';
import { PersonalRecord, VolumeDataPoint, DashboardMetrics } from '../../models/analytics.dto';

@Injectable({
  providedIn: 'root',
})
export class AnalyticsService {
  private readonly baseUrl = API_BASE_URL;

  constructor(private http: HttpClient) { }

  /**
   * Fetches the user's personal records (heaviest lifts per exercise).
   * GET /api/workouts/prs
   */
  GetPersonalRecords(): Observable<PersonalRecord[]> {
    return this.http.get<PersonalRecord[]>(`${this.baseUrl}/workouts/prs`);
  }

  /**
   * Fetches the user's training volume statistics for a given number of past days.
   * GET /api/workouts/volume-stats?days={days}
   * @param days - Number of days to look back (e.g., 30, 60, 90).
   */
  GetVolumeStats(days: number): Observable<VolumeDataPoint[]> {
    return this.http.get<VolumeDataPoint[]>(
      `${this.baseUrl}/workouts/volume-stats?days=${days}`
    );
  }

  /**
   * Fetches the user's dashboard metrics (Streak and Recovery).
   * GET /api/workouts/metrics
   */
  GetDashboardMetrics(): Observable<DashboardMetrics> {
    return this.http.get<DashboardMetrics>(`${this.baseUrl}/workouts/metrics`);
  }
}
