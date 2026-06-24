using ElRehabPrinting.API.DTOs.DesignFiles;
using ElRehabPrinting.API.DTOs.Orders;
using FluentValidation;

namespace ElRehabPrinting.API.Validators
{
    public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderValidator()
        {
            RuleFor(x => x.ProductId).GreaterThan(0);
            RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(10000);
            RuleFor(x => x.Notes).MaximumLength(500);

            RuleFor(x => x.SelectedOptionIds)
                .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
                .WithMessage("Duplicate option IDs are not allowed.");
        }
    }

    public class UpdateOrderValidator : AbstractValidator<UpdateOrderDto>
    {
        public UpdateOrderValidator()
        {
            RuleFor(x => x.Notes).MaximumLength(500);

            RuleFor(x => x.SelectedOptionIds)
                .Must(ids => ids == null || ids.Distinct().Count() == ids.Count)
                .WithMessage("Duplicate option IDs are not allowed.");
        }
    }

    public class RejectOrderValidator : AbstractValidator<RejectOrderDto>
    {
        public RejectOrderValidator()
        {
            RuleFor(x => x.RejectionReason).NotEmpty().MaximumLength(500);
        }
    }

    public class DesignFileUploadValidator : AbstractValidator<DesignFileUploadDto>
    {
        private static readonly string[] AllowedExtensions = { "pdf", "png", "jpg", "jpeg", "tiff" };

        public DesignFileUploadValidator()
        {
            RuleFor(x => x.File).NotNull().WithMessage("Design file is required.");

            RuleFor(x => x.File.Length)
                .LessThanOrEqualTo(52_428_800).WithMessage("File must not exceed 50 MB.")
                .When(x => x.File != null);

            RuleFor(x => x.File.FileName)
                .Must(name => AllowedExtensions.Contains(Path.GetExtension(name).TrimStart('.').ToLower()))
                .WithMessage("Only PDF, PNG, JPG, TIFF files are allowed.")
                .When(x => x.File != null);
        }
    }
}
