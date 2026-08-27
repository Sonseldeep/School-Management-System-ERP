using FluentValidation;
using SchoolERP.Application.Features.Auth.Common;

namespace SchoolERP.Application.Features.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).ApplyPasswordRules();
    }
}
