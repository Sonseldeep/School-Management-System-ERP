using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common;
using SchoolERP.Application.Common.Email;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Domain.Entities;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler(
    IUserRepository userRepository,
    IOtpCodeRepository otpCodeRepository,
    IEmailService emailService,
    IOptions<OtpOptions> otpOptions,
    IOptions<SchoolBrandingOptions> schoolOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<ForgotPasswordCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        // Deliberately always return success-shaped, whether or not the
        // registered accounts. Only actually send a code if the user exists.
        
        if (user is null)
        {
            return Result.Success;
        }
        
        var code = OtpCodeGenerator.Generate();
        
        await otpCodeRepository.AddAsync(new OtpCode
        {
            UserId = user.Id,
            User = user,
            CodeHash = OtpCodeGenerator.Hash(code),
            Purpose = OtpPurpose.PasswordReset,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(otpOptions.Value.ExpiryMinutes),
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        // a password-reset email must never look interchangeable with a
        // verify-your-email one 
        
        var (subject, htmlBody) = EmailTemplates.PasswordResetEmail(
            schoolOptions.Value.Name, code, otpOptions.Value.ExpiryMinutes);
            
        await emailService.SendAsync(user.Email, subject, htmlBody, cancellationToken);

        return Result.Success;
    }
}