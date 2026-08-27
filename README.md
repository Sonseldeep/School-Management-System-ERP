# SchoolERP — Phase 1 + 2A + 2B (complete)

Phase 2B is now feature-complete against your spec: all 9 endpoints, HTML branded emails, OTP attempt-lockout, resend cooldown, and all 5 Angular auth pages.

## What's new in this delivery (on top of the previous one)

**Backend:**
- `OtpCode.AttemptCount` — wrong guesses against the *same* active OTP now increment a real counter; exceeding `Otp:MaxAttempts` (default 5) locks that OTP out even before it expires (`AuthErrors.TooManyOtpAttempts`).
- OTP lookup changed shape: was "find by hash" (a wrong guess matched nothing, so nothing to count); now "find the user's current active OTP for this purpose, then compare hashes" — this is what makes attempt-counting possible at all. Touches `IOtpCodeRepository`, `OtpCodeRepository`, `VerifyEmailOtpCommand`, `ResetPasswordCommand`.
- `ResendVerificationOtpCommand` + `POST /auth/resend-verification` — requires the user to exist and not already be verified, enforces `Otp:ResendCooldownSeconds` (default 60s) via the most recent OTP's timestamp, and invalidates any still-active old OTP before issuing a new one (so an old code can never be accepted after a resend).
- `Program.cs` cleanup: `AddJwtAuthentication()` and `AddAngularCors()` extracted to `SchoolERP.Api/Extensions/`.
- HTML branded emails: `EmailTemplates.cs` (in `Application`, not `Infrastructure` — it's content, not transport) builds distinct verification vs. password-reset templates, both using `School:Name` from config.

**Angular:**
- `features/auth/forgot-password/` and `features/auth/reset-password/` — both wired into routing
- Verify Email page now has a working "Resend code" button with a local cooldown timer
- `AuthService.resendVerification()`; `/auth/resend-verification` added to the interceptor's public-path list

## Database change

`OtpCode` gained an `AttemptCount` column — needs a new migration:

```bash
dotnet ef migrations add AddOtpAttemptCount --project SchoolERP.Infrastructure --startup-project SchoolERP.Api
dotnet ef database update --project SchoolERP.Infrastructure --startup-project SchoolERP.Api
```

## All 9 Auth endpoints

| Method | Route | Auth required |
|---|---|---|
| POST | `/auth/register` | No |
| POST | `/auth/verify-email` | No |
| POST | `/auth/resend-verification` | No |
| POST | `/auth/login` | No |
| POST | `/auth/refresh` | Cookie only |
| POST | `/auth/logout` | Cookie only |
| POST | `/auth/logout-all` | Bearer token |
| POST | `/auth/forgot-password` | No |
| POST | `/auth/reset-password` | No |

## Still open (unchanged from before)

- `OtpOptions.MaxAttempts`/`ResendCooldownSeconds` are hand-picked defaults (5 attempts, 60s), not verified against any requirement beyond your spec's general guidance — tell me if you want different numbers.
- The `/api` route-prefix question is still unanswered; still using no prefix.
- **Verification is still fully on you** — nothing in this delivery has been confirmed working end-to-end by an actual run. The Angular side is `ng build`-verified (zero warnings this time); the backend is not.

## Run it

Same as before, plus the new migration above:

```bash
docker compose up -d
cd backend
dotnet restore && dotnet build
dotnet ef migrations add AddOtpAttemptCount --project SchoolERP.Infrastructure --startup-project SchoolERP.Api
dotnet ef database update --project SchoolERP.Infrastructure --startup-project SchoolERP.Api
dotnet run --project SchoolERP.Api

# separate terminal
cd frontend/schoolerp-web
npm install && npm start
```
