// ===== Application Routes =====
// Lazy-loaded routes with auth guards for protected pages.

import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';

export const routes: Routes = [
  // ===== Auth Routes (Public) =====
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login').then((m) => m.Login),
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register').then((m) => m.Register),
  },

  // ===== Dashboard Route (Protected) =====
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/dashboard/dashboard/dashboard').then(
        (m) => m.Dashboard
      ),
  },

  // ===== Workout Routes (Protected) =====
  {
    path: 'workout/active',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/workout/active-session/active-session').then(
        (m) => m.ActiveSession
      ),
  },
  {
    path: 'workout/history',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/workout/workout-history/workout-history').then(
        (m) => m.WorkoutHistory
      ),
  },

  // ===== Profile Route (Protected) =====
  {
    path: 'profile',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/profile/user-profile/user-profile').then(
        (m) => m.UserProfile
      ),
  },

  // ===== Coach Routes (Protected) =====
  {
    path: 'coach',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/coach/coach-dashboard/coach-dashboard').then(
        (m) => m.CoachDashboard
      ),
  },
  {
    path: 'coach/trainee/:id',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/coach/trainee-history/trainee-history').then(
        (m) => m.TraineeHistory
      ),
  },

  // ===== Default & Wildcard =====
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },
  {
    path: '**',
    redirectTo: 'login',
  },
];
