// ===== Workout History Component =====
// Displays the user's past workout sessions as a timeline/card list.

import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { WorkoutService } from '../../../core/services/workout.service';

@Component({
  selector: 'app-workout-history',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './workout-history.html',
  styleUrl: './workout-history.css',
})
export class WorkoutHistory implements OnInit {
  workoutHistory: any[] = [];
  isLoading = true;
  errorMessage: string | null = null;

  constructor(
    private workoutService: WorkoutService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.LoadHistory();
  }

  /** Fetches past workout sessions from the backend */
  LoadHistory(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.workoutService.GetHistory().subscribe({
      next: (data) => {
        this.workoutHistory = data ?? [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Workout History Error:', err);
        this.isLoading = false;
        // Fallback placeholder data for development
        this.workoutHistory = this.GetPlaceholderHistory();
        this.errorMessage = 'Using demo data — connect the backend for live history.';
        this.cdr.detectChanges();
      },
    });
  }

  /** Returns the pre-calculated total volume from the backend DTO */
  GetTotalVolume(session: any): number {
    return session?.totalVolume ?? 0;
  }

  /** Returns total number of sets in a session */
  GetSetCount(session: any): number {
    return session?.sets?.length ?? 0;
  }

  /** Formats a date string for display */
  FormatDate(dateStr: string): string {
    if (!dateStr) return '—';
    const date = new Date(dateStr);
    return date.toLocaleDateString('en-US', {
      weekday: 'short',
      month: 'short',
      day: 'numeric',
      year: 'numeric',
    });
  }

  /** Returns demo history data when the backend is unavailable */
  private GetPlaceholderHistory(): any[] {
    return [
      {
        id: 1,
        startTime: '2026-05-15T10:00:00Z',
        endTime: '2026-05-15T11:15:00Z',
        sets: [
          { exerciseName: 'Bench Press', weight: 80, reps: 8 },
          { exerciseName: 'Bench Press', weight: 90, reps: 6 },
          { exerciseName: 'Incline DB Press', weight: 30, reps: 10 },
          { exerciseName: 'Cable Fly', weight: 15, reps: 12 },
        ],
      },
      {
        id: 2,
        startTime: '2026-05-13T14:30:00Z',
        endTime: '2026-05-13T15:45:00Z',
        sets: [
          { exerciseName: 'Squat', weight: 120, reps: 5 },
          { exerciseName: 'Squat', weight: 130, reps: 3 },
          { exerciseName: 'Leg Press', weight: 200, reps: 10 },
        ],
      },
      {
        id: 3,
        startTime: '2026-05-11T09:00:00Z',
        endTime: '2026-05-11T10:00:00Z',
        sets: [
          { exerciseName: 'Deadlift', weight: 160, reps: 3 },
          { exerciseName: 'Deadlift', weight: 180, reps: 1 },
          { exerciseName: 'Barbell Row', weight: 70, reps: 8 },
          { exerciseName: 'Pull Ups', weight: 0, reps: 12 },
          { exerciseName: 'Face Pulls', weight: 15, reps: 15 },
        ],
      },
    ];
  }
}
