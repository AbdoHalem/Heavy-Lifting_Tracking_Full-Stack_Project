// ===== Trainee History Component =====
// Displays the workout history of a specific trainee for the coach.

import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { CoachService } from '../../../core/services/coach.service';

@Component({
  selector: 'app-trainee-history',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './trainee-history.html',
  styleUrl: './trainee-history.css',
})
export class TraineeHistory implements OnInit {
  workoutHistory: any[] = [];
  traineeId = '';
  isLoading = true;
  errorMessage: string | null = null;

  constructor(
    private coachService: CoachService,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      this.traineeId = params.get('id') ?? '';
      if (this.traineeId) {
        this.LoadTraineeHistory(this.traineeId);
      }
    });
  }

  /** Fetches the trainee's workout history from the backend */
  LoadTraineeHistory(traineeId: string): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.coachService.GetTraineeHistory(traineeId).subscribe({
      next: (data) => {
        this.workoutHistory = data ?? [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Trainee History Error:', err);
        this.isLoading = false;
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

  /** Returns demo history data for offline development */
  private GetPlaceholderHistory(): any[] {
    return [
      {
        id: 1,
        startTime: '2026-05-20T08:00:00Z',
        endTime: '2026-05-20T09:30:00Z',
        totalVolume: 4200,
        sets: [
          { exerciseName: 'Bench Press', weight: 70, reps: 10 },
          { exerciseName: 'Bench Press', weight: 80, reps: 8 },
          { exerciseName: 'Incline DB Press', weight: 25, reps: 12 },
        ],
      },
      {
        id: 2,
        startTime: '2026-05-18T16:00:00Z',
        endTime: '2026-05-18T17:15:00Z',
        totalVolume: 5800,
        sets: [
          { exerciseName: 'Squat', weight: 100, reps: 8 },
          { exerciseName: 'Squat', weight: 110, reps: 5 },
          { exerciseName: 'Leg Press', weight: 180, reps: 10 },
          { exerciseName: 'Leg Curl', weight: 40, reps: 12 },
        ],
      },
    ];
  }
}
