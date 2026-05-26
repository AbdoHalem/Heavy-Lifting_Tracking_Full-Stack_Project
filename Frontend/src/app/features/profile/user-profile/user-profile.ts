// ===== User Profile Component =====
// Displays and allows editing of the authenticated user's profile data.

import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormControl,
  FormGroup,
  Validators,
} from '@angular/forms';

import { ProfileService } from '../../../core/services/profile.service';
import { AuthService } from '../../../core/services/auth';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './user-profile.html',
  styleUrl: './user-profile.css',
})
export class UserProfile implements OnInit {
  // Direct instantiation — immune to useDefineForClassFields overwrite.
  // No DI dependency (FormBuilder) needed, so it is guaranteed to exist
  // before Angular ever evaluates the template.
  profileForm: FormGroup = new FormGroup({
    fullName: new FormControl('', [Validators.required, Validators.minLength(2)]),
    bodyWeight: new FormControl(null, [Validators.required, Validators.min(20), Validators.max(500)]),
  });

  isLoading = true;
  isSaving = false;
  successMessage: string | null = null;
  errorMessage: string | null = null;
  userData: any = null;

  // ===== Coach Assignment (for Trainees) =====
  availableCoaches: any[] = [];
  isCoachesLoading = false;
  isAssigning = false;
  isCoach = false;
  isUpgrading = false;
  isDowngrading = false;
  userPlan = 0; // 0 = Basic/Free, 1+ = Premium

  constructor(
    private profileService: ProfileService,
    private authService: AuthService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    console.log('Form Initialized Successfully:', this.profileForm instanceof FormGroup);
    this.isCoach = this.authService.IsUserCoach();
    this.LoadProfile();

    // Trainees can explore and assign coaches
    if (!this.isCoach) {
      this.LoadCoaches();
    }
  }

  // ===== Data Loading =====

  /** Fetches the user profile from the backend and patches the form */
  LoadProfile(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.profileService.GetProfile().subscribe({
      next: (data) => {
        // Guard against null/undefined API response
        if (!data) {
          this.isLoading = false;
          this.cdr.detectChanges();
          return;
        }

        this.userData = data;
        // Extract subscription plan to handle premium features
        this.userPlan = data?.subscriptionPlan || 0;

        this.profileForm.patchValue({
          fullName: data?.fullName || '',
          bodyWeight: data?.bodyWeight || null,
        });
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Profile Load Error:', err);
        this.isLoading = false;

        // Fallback to locally stored user data if API is unavailable
        const localUser = this.authService.getUser();
        if (localUser) {
          this.userData = localUser;
          this.profileForm.patchValue({
            fullName: localUser?.fullName || '',
            bodyWeight: null,
          });
        }
        this.errorMessage =
          err.error?.message || 'Failed to load profile. Showing cached data.';
        this.cdr.detectChanges();
      },
    });
  }

  // ===== Save Profile =====

  /** Validates and submits the updated profile to the backend */
  SaveProfile(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.successMessage = null;
    this.errorMessage = null;

    const dto = this.profileForm.value;

    this.profileService.UpdateProfile(dto).subscribe({
      next: (updatedData) => {
        this.isSaving = false;
        this.userData = { ...this.userData, ...updatedData };
        this.successMessage = 'Profile updated successfully!';
        this.cdr.detectChanges();
        // Auto-dismiss the success message after 4 seconds
        setTimeout(() => (this.successMessage = null), 4000);
      },
      error: (err) => {
        this.isSaving = false;
        this.errorMessage =
          err.error?.message || 'Failed to update profile. Please try again.';
        this.cdr.detectChanges();
      },
    });
  }

  // ===== Coach Assignment =====

  /** Fetches the list of available coaches for trainee users */
  LoadCoaches(): void {
    this.isCoachesLoading = true;

    this.profileService.ExploreCoaches().subscribe({
      next: (data) => {
        this.availableCoaches = data ?? [];
        this.isCoachesLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Load Coaches Error:', err);
        this.isCoachesLoading = false;
        // Placeholder coaches for offline development
        this.availableCoaches = [
          { id: 'c1', fullName: 'Coach Ahmed', email: 'ahmed.coach@example.com' },
          { id: 'c2', fullName: 'Coach Sara', email: 'sara.coach@example.com' },
        ];
        this.cdr.detectChanges();
      },
    });
  }

  /** Assigns the selected coach to the current trainee user */
  AssignCoach(coachId: string): void {
    this.isAssigning = true;
    this.errorMessage = null;

    this.profileService.AssignCoach({ coachId }).subscribe({
      next: () => {
        this.isAssigning = false;
        if (this.userData) {
          this.userData.coachId = coachId;
        }
        this.successMessage = 'Coach assigned successfully!';
        this.cdr.detectChanges();
        setTimeout(() => (this.successMessage = null), 4000);
      },
      error: (err) => {
        this.isAssigning = false;
        this.errorMessage =
          err.error?.message || 'Failed to assign coach. Please try again.';
        this.cdr.detectChanges();
      },
    });
  }

  /** Removes the current coach assignment */
  UnassignCoach(): void {
    this.isAssigning = true; // Use the same loading spinner flag
    this.errorMessage = null;

    // Send an empty coachId to trigger the unassign logic in the backend
    this.profileService.AssignCoach({ coachId: '' }).subscribe({
      next: () => {
        this.isAssigning = false;
        if (this.userData) {
          this.userData.coachId = null;
        }
        this.successMessage = 'Coach unassigned. You are now training solo.';
        this.cdr.detectChanges();
        setTimeout(() => (this.successMessage = null), 4000);
      },
      error: (err) => {
        this.isAssigning = false;
        this.errorMessage = err.error?.message || 'Failed to unassign coach.';
        this.cdr.detectChanges();
      }
    });
  }

  // ===== Upgrade Account =====

  /** Upgrades the user to Premium and unlocks the Coaches section */
  UpgradeAccount(): void {
    this.isUpgrading = true;
    this.errorMessage = null;

    this.profileService.UpgradeToPremium().subscribe({
      next: () => {
        this.isUpgrading = false;

        // 1. Update local state to Premium
        this.userPlan = 1;
        if (this.userData) {
          this.userData.subscriptionPlan = 1;
        }

        // 2. Show success message
        this.successMessage = 'Welcome to Premium! You can now explore and assign coaches.';

        // 3. Immediately load the coaches list
        this.LoadCoaches();

        // 4. Force UI update and dismiss message later
        this.cdr.detectChanges();
        setTimeout(() => (this.successMessage = null), 4000);
      },
      error: (err) => {
        this.isUpgrading = false;
        this.errorMessage = typeof err.error === 'string' ? err.error : 'Failed to upgrade account. Please try again.';
        this.cdr.detectChanges();
      }
    });
  }

  /** Cancels the premium subscription and unassigns any coach */
  CancelSubscription(): void {
    this.isDowngrading = true;
    this.errorMessage = null;

    this.profileService.CancelPremium().subscribe({
      next: () => {
        this.isDowngrading = false;

        // Update local state back to Basic
        this.userPlan = 0;
        if (this.userData) {
          this.userData.subscriptionPlan = 0;
          this.userData.coachId = null; // Unassign coach locally
        }

        this.successMessage = 'Your Premium subscription has been cancelled.';
        this.cdr.detectChanges();
        setTimeout(() => (this.successMessage = null), 4000);
      },
      error: (err) => {
        this.isDowngrading = false;
        this.errorMessage = typeof err.error === 'string' ? err.error : 'Failed to cancel subscription.';
        this.cdr.detectChanges();
      }
    });
  }
}
