import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../../core/auth/auth.service';

// Matches the backend's OtpOptions:ResendCooldownSeconds default -- purely a
// UX nicety (disables the button locally); the API enforces the real cooldown.
const RESEND_COOLDOWN_SECONDS = 60;

@Component({
  selector: 'app-verify-email',
  standalone: true,
  imports: [ReactiveFormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  templateUrl: './verify-email.component.html',
})
export class VerifyEmailComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly isSubmitting = signal(false);
  protected readonly serverError = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);

  protected readonly isResending = signal(false);
  protected readonly resendCooldownRemaining = signal(0);

  protected readonly form = this.fb.nonNullable.group({
    email: [this.route.snapshot.queryParamMap.get('email') ?? '', [Validators.required, Validators.email]],
    code: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
  });

  protected submit(): void {
    if (this.form.invalid || this.isSubmitting()) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.serverError.set(null);

    this.authService.verifyEmail(this.form.getRawValue()).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.successMessage.set('Email verified! Redirecting to login...');
        setTimeout(() => this.router.navigate(['/login']), 1500);
      },
      error: (error: HttpErrorResponse) => {
        this.isSubmitting.set(false);
        this.serverError.set(error.error?.detail ?? 'Verification failed. Check the code and try again.');
      },
    });
  }

  protected resend(): void {
    const email = this.form.controls.email.value;
    if (!email || this.isResending() || this.resendCooldownRemaining() > 0) {
      return;
    }

    this.isResending.set(true);
    this.serverError.set(null);

    this.authService.resendVerification({ email }).subscribe({
      next: () => {
        this.isResending.set(false);
        this.successMessage.set('A new code has been sent.');
        this.startCooldown();
      },
      error: (error: HttpErrorResponse) => {
        this.isResending.set(false);
        this.serverError.set(error.error?.detail ?? 'Could not resend the code. Please try again shortly.');
      },
    });
  }

  private startCooldown(): void {
    this.resendCooldownRemaining.set(RESEND_COOLDOWN_SECONDS);
    const interval = setInterval(() => {
      const remaining = this.resendCooldownRemaining() - 1;
      this.resendCooldownRemaining.set(remaining);
      if (remaining <= 0) {
        clearInterval(interval);
      }
    }, 1000);
  }
}
