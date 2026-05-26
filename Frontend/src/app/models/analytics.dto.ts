// ===== Analytics DTOs =====
// Interfaces for analytics and chart data returned by the backend.

/**
 * Represents a single personal record entry (e.g., heaviest bench press).
 */
export interface PersonalRecord {
  exerciseName: string;
  maxWeight: number;
  achievedOn: string;
}

/**
 * Represents a daily volume data point for the line chart.
 */
export interface VolumeDataPoint {
  date: string;
  totalVolume: number;
  totalSets: number;
}

/**
 * Overall analytics summary returned from the backend.
 */
export interface AnalyticsSummary {
  totalWorkouts: number;
  totalExercises: number;
  totalVolume: number;
  streakDays: number;
}

/**
 * Wrapper for workout analytics data (PRs + Volume).
 */
export interface WorkoutAnalytics {
  personalRecords: PersonalRecord[];
  volumeData: VolumeDataPoint[];
  summary: AnalyticsSummary;
}

/**
 * Chart configuration data for rendering in ng2-charts.
 */
export interface ProgressChart {
  labels: string[];
  data: number[];
  label: string;
}

/**
 * Metrics for the dashboard (Streak and Recovery)
 */
export interface DashboardMetrics {
  currentStreak: number;
  recoveryPercentage: number;
  status: string;
}