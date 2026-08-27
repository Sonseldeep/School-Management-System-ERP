using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common;
using SchoolERP.Application.Common.Errors;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Features.Auth.Commands.VerifyEmailOtp;

public class VerifyEmailOtpCommandHandler(
    IUserRepository userRepository,
    IOtpCodeRepository otpCodeRepository,
    IOptions<OtpOptions> otpOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<VerifyEmailOtpCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(VerifyEmailOtpCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            // Same error as "wrong code" -- don't reveal whether the email exists.
            return AuthErrors.InvalidOrExpiredOtp;
        }

        var otp = await otpCodeRepository.GetActiveByPurposeAsync(user.Id, OtpPurpose.EmailVerification, cancellationToken);
        if (otp is null)
        {
            return AuthErrors.InvalidOrExpiredOtp;
        }

        if (otp.AttemptCount >= otpOptions.Value.MaxAttempts)
        {
            return AuthErrors.TooManyOtpAttempts;
        }

        var suppliedHash = OtpCodeGenerator.Hash(request.Code);
        if (otp.CodeHash != suppliedHash)
        {
            otp.AttemptCount++;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return AuthErrors.InvalidOrExpiredOtp;
        }

        otp.ConsumedAtUtc = DateTimeOffset.UtcNow;
        user.EmailVerified = true;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}