using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common;
using SchoolERP.Application.Common.Email;
using SchoolERP.Application.Common.Errors;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Contracts.Features.Auth.Responses;
using SchoolERP.Domain.Entities;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler(
    IUserRepository userRepository,
    IOtpCodeRepository otpCodeRepository,
    IPasswordHasher passwordHasher,
    IEmailService emailService,
    IOptions<OtpOptions> otpOptions,
    IOptions<SchoolBrandingOptions> schoolOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterCommand, ErrorOr<RegisterResponse>>
{
    public async Task<ErrorOr<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.EmailExistsAsync(request.Email, cancellationToken))
        {
            return AuthErrors.EmailAlreadyRegistered;
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHasher.Hash(request.Password),
            EmailVerified = false,
        };
        
        await userRepository.AddAsync(user, cancellationToken);

        var code = OtpCodeGenerator.Generate();
        
        var otp = new OtpCode
        {
            UserId = user.Id,
            User = user,
            CodeHash = OtpCodeGenerator.Hash(code),
            Purpose = OtpPurpose.EmailVerification,
            ExpiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(otpOptions.Value.ExpiryMinutes),
        };
        await otpCodeRepository.AddAsync(otp, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var (subject, htmlBody) = EmailTemplates.VerificationEmail(
            schoolOptions.Value.Name, code, otpOptions.Value.ExpiryMinutes);
        await emailService.SendAsync(user.Email, subject, htmlBody, cancellationToken);

        return new RegisterResponse(user.Id, user.Email);
    }
}