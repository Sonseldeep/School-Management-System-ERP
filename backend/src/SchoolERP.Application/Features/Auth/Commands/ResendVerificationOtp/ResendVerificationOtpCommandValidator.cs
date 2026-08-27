using FluentValidation;

namespace SchoolERP.Application.Features.Auth.Commands.ResendVerificationOtp;

public class ResendVerificationOtpCommandValidator : AbstractValidator<ResendVerificationOtpCommand>
{
    public ResendVerificationOtpCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
