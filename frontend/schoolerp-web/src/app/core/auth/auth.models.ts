// Mirrors SchoolERP.Contracts.Features.Auth.*.  System.Text.Json's default
// camelCase naming policy means the wire format is camelCase even though
// the C# records are PascalCase -- these interfaces match the actual JSON.

export interface RegisterRequest {
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface VerifyEmailOtpRequest {
  email: string;
  code: string;
}

export interface ResendVerificationOtpRequest {
  email: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  email: string;
  code: string;
  newPassword: string;
}

export interface RegisterResponse {
  userId: string;
  email: string;
}

// Deliberately has no refreshToken field -- that only ever lives in the
// HttpOnly cookie, never in a JSON body (see design doc Section 7).
export interface LoginResponse {
  accessToken: string;
  userId: string;
  email: string;
  roles: string[];
}

export interface MessageResponse {
  message: string;
}
