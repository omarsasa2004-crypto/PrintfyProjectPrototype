using ElRehabPrinting.API.DTOs.Users;
using FluentValidation;

namespace ElRehabPrinting.API.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        private static readonly string[] AllowedRoles =
            { "User", "Admin", "Supervisor", "Accountant", "Worker" };

        public CreateUserValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty().MinimumLength(8)
                .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain a digit.");

            RuleFor(x => x.Role)
                .NotEmpty()
                .Must(r => AllowedRoles.Contains(r))
                .WithMessage($"Role must be one of: {string.Join(", ", AllowedRoles)}.");
        }
    }
}