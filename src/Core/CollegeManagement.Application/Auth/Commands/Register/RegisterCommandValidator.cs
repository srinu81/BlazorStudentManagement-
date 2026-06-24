using CollegeManagement.Domain.Identity;
using FluentValidation;

namespace CollegeManagement.Application.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(role => UserRoles.All.Contains(role))
            .WithMessage($"Role must be one of: {string.Join(", ", UserRoles.All)}.");
    }
}
