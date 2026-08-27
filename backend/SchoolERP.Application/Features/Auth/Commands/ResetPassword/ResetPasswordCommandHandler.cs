using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common;
using SchoolERP.Application.Common.Errors;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler(
    IUserRepository userRepository,
    IOtpCodeRepository otpCodeRepository,
    IPasswordHasher passwordHasher,
    IRefreshTokenRepository refreshTokenRepository,
    IOptions<OtpOptions> otpOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<ResetPasswordCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            return AuthErrors.InvalidOrExpiredOtp;
        }

        var otp = await otpCodeRepository.GetActiveByPurposeAsync(user.Id, OtpPurpose.PasswordReset, cancellationToken);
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
        user.PasswordHash = passwordHasher.Hash(request.NewPassword);

        // A password reset should kill every existing session 
        await refreshTokenRepository.RevokeAllForUserAsync(user.Id, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}