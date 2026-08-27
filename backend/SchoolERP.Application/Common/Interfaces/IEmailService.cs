namespace SchoolERP.Application.Common.Interfaces;

public interface IEmailService
{
    // body is HTML -- see Application.Common.Email.EmailTemplates for how
    Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}
