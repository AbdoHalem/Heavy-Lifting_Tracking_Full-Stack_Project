// ===== Workout Service =====
// Handles all workout CRUD operations: sessions, sets, exercises, and history.

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from './base-api';

@Injectable({
  providedIn: 'root',
})
export class WorkoutService {
  private readonly baseUrl = API_BASE_URL;

  constructor(private http: HttpClient) {}

  /**
   * Fetches the list of available exercises from the backend.
   * GET /api/workouts/exercises
   */
  GetExercises(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/workouts/exercises`);
  }

  /**
   * Fetches the user's workout history.
   * GET /api/workouts/history
   */
  GetHistory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/workouts/history`);
  }

  /**
   * Starts a new workout session.
   * POST /api/workouts/start
   */
  StartSession(dto: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/workouts/start`, dto);
  }

  /**
   * Adds a set to the current workout session.
   * POST /api/workouts/add-set
   */
  AddSet(dto: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/workouts/add-set`, dto);
  }

  /**
   * Ends an active workout session.
   * PUT /api/workouts/sessions/{id}/end
   */
  EndSession(id: number): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/workouts/sessions/${id}/end`, {});
  }

  /**
   * Updates an existing set's data (reps, weight, etc.).
   * PUT /api/workouts/sets/{id}
   */
  UpdateSet(id: number, dto: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/workouts/sets/${id}`, dto);
  }

  /**
   * Deletes a set from a workout session.
   * DELETE /api/workouts/sets/{id}
   */
  DeleteSet(id: number): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}/workouts/sets/${id}`);
  }

  /**
   * Deletes an entire workout session.
   * DELETE /api/workouts/sessions/{id}
   */
  DeleteSession(id: number): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}/workouts/sessions/${id}`);
  }
}
