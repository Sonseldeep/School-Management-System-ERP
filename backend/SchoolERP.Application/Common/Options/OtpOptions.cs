namespace SchoolERP.Application.Common.Options;

// Bound from configuration section "Otp".
public class OtpOptions
{
    public const string SectionName = "Otp";

    public int ExpiryMinutes { get; set; } = 10;

    // Wrong guesses against the SAME active OTP -- exceeding this locks that
    // OTP out (it must be resent) even though it hasn't expired yet.
    public int MaxAttempts { get; set; } = 5;

    // Minimum time between resend requests for the same user+purpose, to
    // stop someone from hammering the email-sending endpoint.
    public int ResendCooldownSeconds { get; set; } = 60;
}
