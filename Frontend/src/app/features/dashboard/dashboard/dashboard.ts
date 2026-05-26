// ===== Dashboard Component =====
// Main dashboard with Chart.js visualizations for PRs (bar) and volume (line).

import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';

import { AnalyticsService } from '../../../core/services/analytics.service';
import { AuthService } from '../../../core/services/auth';
import { PersonalRecord, VolumeDataPoint, DashboardMetrics } from '../../../models/analytics.dto';
import { ProfileService } from '../../../core/services/profile.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, BaseChartDirective],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {
  // ===== User Info (camelCase) =====
  userName = '';
  isCoach = false;
  isLoading = true;
  errorMessage: string | null = null;
  userData: any = null;

  // ===== Personal Records Chart (Bar) =====
  prChartLabels: string[] = [];
  prChartData: ChartConfiguration<'bar'>['data'] = {
    labels: [],
    datasets: [],
  };
  prChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false },
      title: { display: false },
    },
    scales: {
      y: {
        beginAtZero: true,
        ticks: { color: 'rgba(204,195,215,0.7)', font: { family: 'Space Grotesk', size: 11 } },
        grid: { color: 'rgba(255,255,255,0.05)' },
      },
      x: {
        ticks: { color: 'rgba(204,195,215,0.7)', font: { family: 'Space Grotesk', size: 11 } },
        grid: { display: false },
      },
    },
  };
  prChartType = 'bar' as const;

  // ===== Volume Stats Chart (Line) =====
  volumeChartLabels: string[] = [];
  volumeChartData: ChartConfiguration<'line'>['data'] = {
    labels: [],
    datasets: [],
  };
  volumeChartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false },
      title: { display: false },
    },
    scales: {
      y: {
        beginAtZero: true,
        ticks: { color: 'rgba(204,195,215,0.7)', font: { family: 'Space Grotesk', size: 11 } },
        grid: { color: 'rgba(255,255,255,0.05)' },
      },
      x: {
        ticks: { color: 'rgba(204,195,215,0.7)', font: { family: 'Space Grotesk', size: 11 }, maxRotation: 45 },
        grid: { display: false },
      },
    },
    elements: {
      line: { tension: 0.35 },
      point: { radius: 3, hoverRadius: 6 },
    },
  };
  volumeChartType = 'line' as const;

  // ===== Quick Stats =====
  totalPrs = 0;
  topLift = '';
  volumeDays = 30;
  // New variables for dynamic metrics
  currentStreak = 0;
  recoveryPercentage = 100;
  recoveryStatus = 'Active';

  constructor(
    private analyticsService: AnalyticsService,
    private authService: AuthService,
    private profileService: ProfileService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    const user = this.authService.getUser();
    this.userData = user || {};
    // Initialize with empty string to avoid weird UI glitches before data loads
    this.userName = this.userData?.fullName || '';
    this.isCoach = this.authService.IsUserCoach();

    // Fetch profile data from server to get the real name
    this.profileService.GetProfile().subscribe({
      next: (profile: any) => {
        // Handle both camelCase and PascalCase just in case depending on JSON serializer
        const fetchedName = profile?.fullName || profile?.FullName;
        if (fetchedName) {
          this.userName = fetchedName;
          this.userData = { ...this.userData, fullName: fetchedName };
          // Force Angular to update the view instantly
          this.cdr.detectChanges();
        }
      },
      error: (err) => console.error('Could not load profile name', err)
    });

    this.LoadDashboardData();
  }

  // ===== Data Loading =====

  /**
   * Fetches both personal records and volume stats from the analytics service.
   * Populates Chart.js datasets on success; shows placeholder data on error.
   */
  LoadDashboardData(): void {
    this.isLoading = true;
    this.errorMessage = null;

    // 1. Fetch Personal Records
    this.analyticsService.GetPersonalRecords().subscribe({
      next: (records: PersonalRecord[]) => {
        this.BuildPrChart(records);
        // Force Angular to update the chart canvas instantly
        this.cdr.detectChanges();
      },
      error: () => {
        this.BuildPrChart(this.GetPlaceholderPrs());
        this.errorMessage = 'Using demo data — connect the backend for live stats.';
        this.cdr.detectChanges();
      },
    });

    // 2. Fetch Volume Stats
    this.analyticsService.GetVolumeStats(this.volumeDays).subscribe({
      next: (data: VolumeDataPoint[]) => {
        this.BuildVolumeChart(data);
        this.isLoading = false;
        // Force Angular to update the chart canvas instantly
        this.cdr.detectChanges();
      },
      error: () => {
        this.BuildVolumeChart(this.GetPlaceholderVolume());
        this.isLoading = false;
        this.cdr.detectChanges();
      },
    });

    // 3. Fetch Dashboard Metrics (Streak & Recovery)
    this.analyticsService.GetDashboardMetrics().subscribe({
      next: (metrics: DashboardMetrics) => {
        this.currentStreak = metrics.currentStreak;
        this.recoveryPercentage = metrics.recoveryPercentage;
        this.recoveryStatus = metrics.status;
        // Force Angular to update the stats UI instantly
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Failed to load metrics', err);
        this.cdr.detectChanges();
      }
    });
  }

  // ===== Chart Builders =====

  /** Constructs the bar chart dataset from personal records */
  BuildPrChart(records: PersonalRecord[]): void {
    this.totalPrs = records.length;
    this.topLift = records.length
      ? records.reduce((max, r) => (r.maxWeight > max.maxWeight ? r : max), records[0]).exerciseName
      : '—';

    this.prChartData = {
      labels: records.map((r) => r.exerciseName),
      datasets: [
        {
          data: records.map((r) => r.maxWeight),
          backgroundColor: [
            'rgba(211, 187, 255, 0.8)',
            'rgba(109, 40, 217, 0.8)',
            'rgba(76, 215, 246, 0.7)',
            'rgba(78, 222, 163, 0.7)',
            'rgba(172, 237, 255, 0.6)',
            'rgba(211, 187, 255, 0.6)',
          ],
          borderRadius: 8,
          borderSkipped: false,
        },
      ],
    };
  }

  /** Constructs the line chart dataset from volume data points */
  BuildVolumeChart(data: VolumeDataPoint[]): void {
    this.volumeChartData = {
      labels: data.map((d) => {
        const date = new Date(d.date);
        return `${date.getMonth() + 1}/${date.getDate()}`;
      }),
      datasets: [
        {
          data: data.map((d) => d.totalVolume),
          borderColor: '#d3bbff',
          backgroundColor: 'rgba(109, 40, 217, 0.15)',
          fill: true,
          pointBackgroundColor: '#d3bbff',
          pointBorderColor: '#1d2026',
          pointBorderWidth: 2,
        },
      ],
    };
  }

  // ===== Placeholder Data =====

  /** Returns demo personal records for when the backend is unavailable */
  GetPlaceholderPrs(): PersonalRecord[] {
    return [
      { exerciseName: 'Bench Press', maxWeight: 100, achievedOn: '2026-05-01' },
      { exerciseName: 'Squat', maxWeight: 140, achievedOn: '2026-04-28' },
      { exerciseName: 'Deadlift', maxWeight: 180, achievedOn: '2026-05-05' },
      { exerciseName: 'OHP', maxWeight: 65, achievedOn: '2026-04-20' },
      { exerciseName: 'Barbell Row', maxWeight: 90, achievedOn: '2026-05-08' },
    ];
  }

  /** Returns demo volume data points for when the backend is unavailable */
  GetPlaceholderVolume(): VolumeDataPoint[] {
    const dataPoints: VolumeDataPoint[] = [];
    const today = new Date();
    for (let i = 29; i >= 0; i--) {
      const date = new Date(today);
      date.setDate(today.getDate() - i);
      dataPoints.push({
        date: date.toISOString(),
        totalVolume: Math.floor(Math.random() * 8000) + 2000,
        totalSets: Math.floor(Math.random() * 20) + 5,
      });
    }
    return dataPoints;
  }
}
