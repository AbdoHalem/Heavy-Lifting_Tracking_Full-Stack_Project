// ===== Coach Service =====
// Handles coach-specific operations: viewing trainees and their workout history.

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './base-api';

@Injectable({
  providedIn: 'root',
})
export class CoachService {
  private readonly baseUrl = API_BASE_URL;

  constructor(private http: HttpClient) {}

  /**
   * Fetches the list of trainees assigned to the authenticated coach.
   * GET /api/Coach/trainees
   */
  GetTrainees(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/Coach/trainees`);
  }

  /**
   * Fetches the workout history of a specific trainee.
   * GET /api/Coach/trainees/{traineeId}/history
   * @param traineeId - The ID of the trainee whose history to fetch.
   */
  GetTraineeHistory(traineeId: string): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.baseUrl}/Coach/trainees/${traineeId}/history`
    );
  }
}
