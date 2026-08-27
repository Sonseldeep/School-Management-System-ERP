using ErrorOr;

namespace SchoolERP.Application.Common.Errors;

// Central catalog of Auth-specific errors -- handlers return these via
// ErrorOr rather than throwing, and the controller maps them to HTTP status
public static class AuthErrors
{
    public static Error EmailAlreadyRegistered => Error.Conflict(
        code: "Auth.EmailAlreadyRegistered",
        description: "An account with this email already exists.");

    public static Error InvalidCredentials => Error.Unauthorized(
        code: "Auth.InvalidCredentials",
        description: "Email or password is incorrect.");

    public static Error AccountNotVerified => Error.Forbidden(
        code: "Auth.AccountNotVerified",
        description: "Please verify your email before logging in.");

    public static Error AccountInactive => Error.Forbidden(
        code: "Auth.AccountInactive",
        description: "This account has been deactivated.");

    public static Error InvalidOrExpiredOtp => Error.Unauthorized(
        code: "Auth.InvalidOrExpiredOtp",
        description: "The verification code is invalid or has expired.");

    public static Error TooManyOtpAttempts => Error.Forbidden(
        code: "Auth.TooManyOtpAttempts",
        description: "Too many incorrect attempts. Request a new code.");

    public static Error AlreadyVerified => Error.Conflict(
        code: "Auth.AlreadyVerified",
        description: "This email is already verified.");

    public static Error ResendCooldownActive => Error.Validation(
        code: "Auth.ResendCooldownActive",
        description: "Please wait before requesting another code.");

    public static Error InvalidOrExpiredRefreshToken => Error.Unauthorized(
        code: "Auth.InvalidOrExpiredRefreshToken",
        description: "Session has expired. Please log in again.");

    public static Error UserNotFound => Error.NotFound(
        code: "Auth.UserNotFound",
        description: "User not found.");
}
