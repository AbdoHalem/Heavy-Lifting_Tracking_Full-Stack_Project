// ===== Register Component =====
// Handles new user registration with reactive form and AuthService integration.

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../../core/services/auth';
import { RegisterDto } from '../../../models/auth.dto';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register implements OnInit {
  registerForm!: FormGroup;
  isLoading = false;
  errorMessage: string | null = null;
  showPassword = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // Redirect if already authenticated
    if (this.authService.isAuthenticated()) {
      this.router.navigate(['/dashboard']);
      return;
    }

    // Initialize the reactive registration form with validation
    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      bodyWeight: [null, [Validators.required, Validators.min(20), Validators.max(500)]],
      isMale: [true, Validators.required],
      subscriptionPlan: [0, [Validators.required]],
    });
  }

  /** Toggle password visibility */
  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  /** Handle form submission */
  onSubmit(): void {
    if (this.registerForm.invalid) {
      // Mark all fields as touched to trigger validation messages
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = null;

    const dto: RegisterDto = {
      ...this.registerForm.value,
      subscriptionPlan: Number(this.registerForm.value.subscriptionPlan),
    };

    this.authService.register(dto).subscribe({
      next: () => {
        this.isLoading = false;
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage =
          err.error?.message ||
          err.error?.title ||
          'Registration failed. Please check your details and try again.';
      },
    });
  }
}
