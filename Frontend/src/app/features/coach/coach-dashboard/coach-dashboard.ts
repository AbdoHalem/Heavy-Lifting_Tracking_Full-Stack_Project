// ===== Coach Dashboard Component =====
// Displays a grid of trainee cards for the authenticated coach.

import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

import { CoachService } from '../../../core/services/coach.service';

@Component({
  selector: 'app-coach-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './coach-dashboard.html',
  styleUrl: './coach-dashboard.css',
})
export class CoachDashboard implements OnInit {
  trainees: any[] = [];
  isLoading = true;
  errorMessage: string | null = null;

  constructor(
    private coachService: CoachService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.LoadTrainees();
  }

  /** Fetches the list of trainees assigned to this coach */
  LoadTrainees(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.coachService.GetTrainees().subscribe({
      next: (data) => {
        this.trainees = data ?? [];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Load Trainees Error:', err);
        this.isLoading = false;
        this.trainees = this.GetPlaceholderTrainees();
        this.errorMessage = 'Using demo data — connect the backend for live trainee list.';
        this.cdr.detectChanges();
      },
    });
  }

  /** Returns demo trainees for offline development */
  private GetPlaceholderTrainees(): any[] {
    return [
      { id: '1', fullName: 'Ahmed Hassan', email: 'ahmed@example.com', bodyWeight: 82 },
      { id: '2', fullName: 'Sara Mostafa', email: 'sara@example.com', bodyWeight: 58 },
      { id: '3', fullName: 'Omar Khaled', email: 'omar@example.com', bodyWeight: 95 },
      { id: '4', fullName: 'Nour Ali', email: 'nour@example.com', bodyWeight: 64 },
    ];
  }
}
