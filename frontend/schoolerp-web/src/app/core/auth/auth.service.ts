import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, finalize, map, of, shareReplay, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  RegisterRequest, LoginRequest, VerifyEmailOtpRequest, ResendVerificationOtpRequest,
  ForgotPasswordRequest, ResetPasswordRequest,
  RegisterResponse, LoginResponse, MessageResponse,
} from './auth.models';

export interface CurrentUser {
  userId: string;
  email: string;
  roles: string[];
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/auth`;

  // In-memory only -- NEVER localStorage/sessionStorage (XSS exfiltration
  // risk, design doc Section 9). Lost on a hard page reload by design;
  // tryRestoreSession() recovers it from the HttpOnly refresh cookie.
  private readonly accessTokenSignal = signal<string | null>(null);
  private readonly currentUserSignal = signal<CurrentUser | null>(null);

  readonly isAuthenticated = computed(() => this.accessTokenSignal() !== null);
  readonly currentUser = this.currentUserSignal.asReadonly();

  // Single-flight in-progress refresh call, shared by every concurrent 401
  // via shareReplay(1) -- this is what stops the interceptor from firing a
  // refresh storm when several requests 401 at the same moment.
  private refreshInFlight$: Observable<LoginResponse> | null = null;

  getAccessToken(): string | null {
    return this.accessTokenSignal();
  }

  register(request: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(`${this.baseUrl}/register`, request);
  }

  verifyEmail(request: VerifyEmailOtpRequest): Observable<MessageResponse> {
    return this.http.post<MessageResponse>(`${this.baseUrl}/verify-email`, request);
  }

  resendVerification(request: ResendVerificationOtpRequest): Observable<MessageResponse> {
    return this.http.post<MessageResponse>(`${this.baseUrl}/resend-verification`, request);
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    // withCredentials so the browser accepts/sends the HttpOnly refresh cookie.
    return this.http
      .post<LoginResponse>(`${this.baseUrl}/login`, request, { withCredentials: true })
      .pipe(tap((response) => this.setSession(response)));
  }

  // Called by the interceptor on 401, and once on app startup / by the
  // route guard to silently restore a session from the cookie after reload.
  refreshOnce(): Observable<LoginResponse> {
    if (!this.refreshInFlight$) {
      this.refreshInFlight$ = this.http
        .post<LoginResponse>(`${this.baseUrl}/refresh`, {}, { withCredentials: true })
        .pipe(
          tap((response) => this.setSession(response)),
          finalize(() => { this.refreshInFlight$ = null; }),
          shareReplay(1),
        );
    }
    return this.refreshInFlight$;
  }

  tryRestoreSession(): Observable<boolean> {
    return this.refreshOnce().pipe(
      map(() => true),
      catchError(() => {
        this.clearSession();
        return of(false);
      }),
    );
  }

  logout(): Observable<MessageResponse> {
    return this.http
      .post<MessageResponse>(`${this.baseUrl}/logout`, {}, { withCredentials: true })
      .pipe(tap(() => this.clearSession()));
  }

  logoutAll(): Observable<MessageResponse> {
    return this.http
      .post<MessageResponse>(`${this.baseUrl}/logout-all`, {}, { withCredentials: true })
      .pipe(tap(() => this.clearSession()));
  }

  forgotPassword(request: ForgotPasswordRequest): Observable<MessageResponse> {
    return this.http.post<MessageResponse>(`${this.baseUrl}/forgot-password`, request);
  }

  resetPassword(request: ResetPasswordRequest): Observable<MessageResponse> {
    return this.http.post<MessageResponse>(`${this.baseUrl}/reset-password`, request);
  }

  clearSession(): void {
    this.accessTokenSignal.set(null);
    this.currentUserSignal.set(null);
  }

  private setSession(response: LoginResponse): void {
    this.accessTokenSignal.set(response.accessToken);
    this.currentUserSignal.set({
      userId: response.userId,
      email: response.email,
      roles: response.roles,
    });
  }
}
