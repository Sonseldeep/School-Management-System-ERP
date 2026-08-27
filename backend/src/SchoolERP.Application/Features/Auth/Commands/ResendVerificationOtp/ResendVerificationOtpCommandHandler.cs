using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common;
using SchoolERP.Application.Common.Email;
using SchoolERP.Application.Common.Errors;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Domain.Entities;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Features.Auth.Commands.ResendVerificationOtp;

public class ResendVerificationOtpCommandHandler(
    IUserRepository userRepository,
    IOtpCodeRepository otpCodeRepository,
    IEmailService emailService,
    IOptions<OtpOptions> otpOptions,
    IOptions<SchoolBrandingOptions> schoolOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<ResendVerificationOtpCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(ResendVerificationOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            return AuthErrors.UserNotFound;
        }

        if (user.EmailVerified)
        {
            return AuthErrors.AlreadyVerified;
        }

        var mostRecent = await otpCodeRepository.GetMostRecentByPurposeAsync(user.Id, OtpPurpose.EmailVerification, cancellationToken);
        if (mostRecent is not null)
        {
            var cooldownEndsAt = mostRecent.CreatedAtUtc.AddSeconds(otpOptions.Value.ResendCooldownSeconds);
            if (DateTimeOffset.UtcNow < cooldownEndsAt)
            {
                return AuthErrors.ResendCooldownActive;
            }
        }

        // A resent code invalidates any still-active previous one -- only
        // the newest code for a purpose is ever accepted
        await otpCodeRepository.InvalidateActiveByPurposeAsync(user.Id, OtpPurpose.EmailVerification, cancellationToken);

        var code = OtpCodeGenerator.Generate();
        await otpCodeRepository.AddAsync(new OtpCode
        {
            UserId = user.Id,
            User = user,
            CodeHash = OtpCodeGenerator.Hash(code),
            Purpose = OtpPurpose.EmailVerification,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(otpOptions.Value.ExpiryMinutes),
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var (subject, htmlBody) = EmailTemplates.VerificationEmail(
            schoolOptions.Value.Name, code, otpOptions.Value.ExpiryMinutes);
        
        await emailService.SendAsync(user.Email, subject, htmlBody, cancellationToken);

        return Result.Success;
    }
}