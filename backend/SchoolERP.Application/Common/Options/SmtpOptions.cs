namespace SchoolERP.Application.Common.Options;

// Non-secret fields (Host/Port/SenderEmail/SenderName) are safe in
// appsettings.Development.json. Username/Password are deliberately NOT
// required here -- they're supplied via dotnet user-secrets, never committed.
public class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string? Username { get; set; } = string.Empty;
    public string? Password { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "SchoolERP";
}
