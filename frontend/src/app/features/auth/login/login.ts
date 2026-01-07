import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth as AuthService } from '../../../core/auth/auth';
import { MATERIAL_IMPORTS } from '../../../shared/material';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, ...MATERIAL_IMPORTS],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  // UI state (signals)
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly currentYear = new Date().getFullYear();
  hidePassword = true;

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
  });

  /**
   * Handles user login submission.
   */
  login(): void {
    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);

    const { email, password } = this.form.getRawValue();

    this.authService.login(email, password).subscribe({
      next: ({ token }) => {
        this.authService.storeToken(token);
        this.router.navigate(['/tasks']);
      },
      error: err => this.handleLoginError(err),
    });
  }

  /**
   * Handles authentication errors.
   */
  private handleLoginError(error: unknown): void {
    const message =
      typeof error === 'object' &&
      error !== null &&
      'status' in error &&
      (error as { status: number }).status === 401
        ? 'Invalid email or password'
        : 'Something went wrong. Please try again.';

    this.errorMessage.set(message);
    this.isSubmitting.set(false);
  }
}
