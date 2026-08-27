namespace SchoolERP.Application.Common.Email;

// Builds the subject + HTML body for each OTP purpose. Lives in Application,
// not Infrastructure -- this is business content (what the email says for a
// given purpose), not a transport concern. MailKit stays fully isolated in
// Infrastructure.Email.SmtpEmailService, which just sends whatever HTML it's
// handed. Verification and password-reset emails are deliberately distinct
// templates, never a shared generic "here is your code" message, so a user
// can never mistake one purpose for the other.
public static class EmailTemplates
{
    public static (string Subject, string HtmlBody) VerificationEmail(string schoolName, string code, int expiryMinutes)
    {
        var subject = $"Verify your email for {schoolName}";
        var intro = "Welcome! Use the code below to verify your email address and activate your account.";
        var body = BuildOtpEmailHtml(schoolName, "Verify your email", intro, code, expiryMinutes);
        return (subject, body);
    }

    public static (string Subject, string HtmlBody) PasswordResetEmail(string schoolName, string code, int expiryMinutes)
    {
        var subject = $"Reset your password for {schoolName}";
        var intro = "We received a request to reset your password. Use the code below to continue. " +
                     "If you didn't request this, you can safely ignore this email -- your password won't change.";
        var body = BuildOtpEmailHtml(schoolName, "Reset your password", intro, code, expiryMinutes);
        return (subject, body);
    }

    // Shared visual shell for both templates -- inline CSS throughout,
    // deliberately, since most email clients strip <style> blocks and
    // linked stylesheets entirely.
    private static string BuildOtpEmailHtml(string schoolName, string heading, string introText, string code, int expiryMinutes) => $"""
        <!DOCTYPE html>
        <html>
        <head><meta charset="utf-8" /></head>
        <body style="margin:0;padding:0;background-color:#f4f5f7;font-family:'Segoe UI', Roboto, Helvetica, Arial, sans-serif;">
          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f5f7;padding:32px 0;">
            <tr>
              <td align="center">
                <table role="presentation" width="480" cellpadding="0" cellspacing="0" style="background-color:#ffffff;border-radius:8px;overflow:hidden;box-shadow:0 1px 3px rgba(0,0,0,0.1);">
                  <tr>
                    <td style="background-color:#1a237e;padding:20px 32px;">
                      <span style="color:#ffffff;font-size:18px;font-weight:600;">{schoolName}</span>
                    </td>
                  </tr>
                  <tr>
                    <td style="padding:32px;">
                      <h1 style="margin:0 0 12px;font-size:20px;color:#1a1a1a;">{heading}</h1>
                      <p style="margin:0 0 24px;font-size:14px;line-height:1.5;color:#4a4a4a;">{introText}</p>
                      <div style="text-align:center;margin:0 0 24px;">
                        <span style="display:inline-block;font-size:32px;font-weight:700;letter-spacing:8px;color:#1a237e;background-color:#eef0fb;padding:16px 24px;border-radius:6px;">{code}</span>
                      </div>
                      <p style="margin:0;font-size:13px;color:#8a8a8a;">This code expires in {expiryMinutes} minutes. Never share it with anyone, including SchoolERP staff.</p>
                    </td>
                  </tr>
                  <tr>
                    <td style="padding:16px 32px;background-color:#f9f9fb;font-size:12px;color:#a0a0a0;">
                      &copy; {DateTimeOffset.UtcNow.Year} {schoolName}. This is an automated message -- please don't reply.
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </body>
        </html>
        """;
}
