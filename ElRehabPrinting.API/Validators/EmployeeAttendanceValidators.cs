using ElRehabPrinting.API.DTOs.Attendance;
using ElRehabPrinting.API.DTOs.Employees;
using FluentValidation;

namespace ElRehabPrinting.API.Validators
{
    public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
    {
        private static readonly string[] AllowedGenders = { "Male", "Female" };

        public CreateEmployeeValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.NationalId).NotEmpty().MaximumLength(20);

            RuleFor(x => x.Gender)
                .NotEmpty()
                .Must(g => AllowedGenders.Contains(g))
                .WithMessage("Gender must be Male or Female.");

            RuleFor(x => x.Phone)
                .NotEmpty().Matches(@"^\d{10,15}$").WithMessage("Phone must be 10–15 digits.");

            RuleFor(x => x.Salary).GreaterThan(0);

            RuleFor(x => x.HireDate)
                .Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Hire date cannot be in the future.");
        }
    }

    public class CheckInValidator : AbstractValidator<CheckInDto>
    {
        public CheckInValidator()
        {
            RuleFor(x => x.EmployeeId).GreaterThan(0);
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }

    public class CheckOutValidator : AbstractValidator<CheckOutDto>
    {
        public CheckOutValidator()
        {
            RuleFor(x => x.EmployeeId).GreaterThan(0);
        }
    }
}
