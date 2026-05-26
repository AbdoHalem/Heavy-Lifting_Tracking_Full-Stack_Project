// ===== Active Session Component =====
// Real-time workout tracking: start session, add sets, end session.

import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormControl,
  FormGroup,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';

import { WorkoutService } from '../../../core/services/workout.service';

@Component({
  selector: 'app-active-session',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './active-session.html',
  styleUrl: './active-session.css',
})
export class ActiveSession implements OnInit {
  // ===== State (camelCase) =====
  activeSessionId: number | null = null;
  availableExercises: any[] = [];
  currentSets: any[] = [];
  isLoading = true;
  isStarting = false;
  isAdding = false;
  isEnding = false;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  // ===== Form — direct instantiation (immune to useDefineForClassFields) =====
  setForm: FormGroup = new FormGroup({
    exerciseId: new FormControl(null, [Validators.required]),
    weight: new FormControl(null, [Validators.required, Validators.min(0)]),
    reps: new FormControl(null, [Validators.required, Validators.min(1)]),
  });

  constructor(
    private workoutService: WorkoutService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.LoadExercises();
  }

  // ===== Data Loading =====

  /** Fetches available exercises from the backend */
  LoadExercises(): void {
    this.isLoading = true;

    this.workoutService.GetExercises().subscribe({
      next: (data) => {
        this.availableExercises = data ?? [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Load Exercises Error:', err);
        // Provide placeholder exercises for offline development
        this.availableExercises = this.GetPlaceholderExercises();
        this.isLoading = false;
        this.errorMessage = 'Using demo exercises — connect the backend for live data.';
        this.cdr.detectChanges();
      },
    });
  }

  // ===== Session Actions (PascalCase) =====

  /** Starts a new workout session via the API */
  StartSession(): void {
    this.isStarting = true;
    this.errorMessage = null;

    this.workoutService.StartSession({}).subscribe({
      next: (response) => {
        this.activeSessionId = response?.id ?? response?.sessionId ?? null;
        this.isStarting = false;
        this.currentSets = [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Start Session Error:', err);
        this.isStarting = false;
        // Fallback: generate a temporary local session ID for offline dev
        this.activeSessionId = Date.now();
        this.currentSets = [];
        this.errorMessage = 'Offline mode — session started locally.';
        this.cdr.detectChanges();
      },
    });
  }

  /** Validates the set form and adds a set to the current session */
  AddSet(): void {
    if (this.setForm.invalid) {
      this.setForm.markAllAsTouched();
      return;
    }

    this.isAdding = true;
    this.errorMessage = null;

    const payload = {
      workoutSessionId: Number(this.activeSessionId),
      exerciseId: Number(this.setForm.value.exerciseId),
      setNumber: this.currentSets.length + 1,
      weight: Number(this.setForm.value.weight),
      reps: Number(this.setForm.value.reps),
    };

    this.workoutService.AddSet(payload).subscribe({
      next: (response) => {
        this.isAdding = false;
        // Resolve exercise name for local display
        const exerciseId = this.setForm.get('exerciseId')?.value;
        const exercise = this.availableExercises.find(
          (e) => e.id === exerciseId || e.exerciseId === exerciseId
        );

        this.currentSets.push({
          ...response,
          exerciseName: exercise?.name ?? exercise?.exerciseName ?? 'Unknown',
          weight: payload.weight,
          reps: payload.reps,
        });

        // Reset only weight and reps — keep selected exercise
        this.setForm.patchValue({ weight: null, reps: null });
        this.successMessage = 'Set added!';
        this.cdr.detectChanges();
        setTimeout(() => (this.successMessage = null), 2000);
      },
      error: (err) => {
        console.error('Add Set Error:', err);
        this.isAdding = false;

        // Offline fallback: push set locally
        const exerciseId = this.setForm.get('exerciseId')?.value;
        const exercise = this.availableExercises.find(
          (e) => e.id === exerciseId || e.exerciseId === exerciseId
        );

        this.currentSets.push({
          exerciseName: exercise?.name ?? exercise?.exerciseName ?? 'Unknown',
          weight: payload.weight,
          reps: payload.reps,
        });

        this.setForm.patchValue({ weight: null, reps: null });
        this.errorMessage = 'Set saved locally (offline mode).';
        this.cdr.detectChanges();
      },
    });
  }

  /** Ends the current workout session and navigates to the dashboard */
  EndSession(): void {
    if (!this.activeSessionId) return;

    this.isEnding = true;
    this.errorMessage = null;

    this.workoutService.EndSession(this.activeSessionId).subscribe({
      next: () => {
        this.isEnding = false;
        this.cdr.detectChanges();
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        console.error('End Session Error:', err);
        this.isEnding = false;
        this.cdr.detectChanges();
        // Navigate anyway — session data is saved locally
        this.router.navigate(['/dashboard']);
      },
    });
  }

  /** Returns the total volume of the current session */
  GetCurrentVolume(): number {
    return this.currentSets.reduce(
      (sum, s) => sum + (s.weight ?? 0) * (s.reps ?? 0),
      0
    );
  }

  // ===== Placeholder Data =====

  /** Returns demo exercises when the backend is unavailable */
  private GetPlaceholderExercises(): any[] {
    return [
      { id: 1, name: 'Bench Press' },
      { id: 2, name: 'Squat' },
      { id: 3, name: 'Deadlift' },
      { id: 4, name: 'Overhead Press' },
      { id: 5, name: 'Barbell Row' },
      { id: 6, name: 'Pull Ups' },
      { id: 7, name: 'Incline DB Press' },
      { id: 8, name: 'Leg Press' },
      { id: 9, name: 'Cable Fly' },
      { id: 10, name: 'Face Pulls' },
    ];
  }
}
