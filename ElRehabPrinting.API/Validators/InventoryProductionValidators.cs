using ElRehabPrinting.API.DTOs.Inventory;
using ElRehabPrinting.API.DTOs.ProductionJobs;
using FluentValidation;

namespace ElRehabPrinting.API.Validators
{
    public class CreateInventoryItemValidator : AbstractValidator<CreateInventoryItemDto>
    {
        public CreateInventoryItemValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Unit).NotEmpty().MaximumLength(50);
            RuleFor(x => x.QuantityInStock).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ReorderThreshold).GreaterThanOrEqualTo(0);
            RuleFor(x => x.UnitCost).GreaterThan(0);
        }
    }

    public class UpdateInventoryItemValidator : AbstractValidator<UpdateInventoryItemDto>
    {
        public UpdateInventoryItemValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Unit).NotEmpty().MaximumLength(50);
            RuleFor(x => x.ReorderThreshold).GreaterThanOrEqualTo(0);
            RuleFor(x => x.UnitCost).GreaterThan(0);
        }
    }

    public class CreateProductionJobValidator : AbstractValidator<CreateProductionJobDto>
    {
        public CreateProductionJobValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);

            RuleFor(x => x.EstimatedCompletion)
                .Must(d => d > DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Estimated completion must be a future date.");

            RuleFor(x => x.WorkerNotes).MaximumLength(500);
        }
    }

    public class UpdateProductionJobValidator : AbstractValidator<UpdateProductionJobDto>
    {
        public UpdateProductionJobValidator()
        {
            RuleFor(x => x.EstimatedCompletion)
                .Must(d => d > DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Estimated completion must be a future date.");

            RuleFor(x => x.WorkerNotes).MaximumLength(500);
        }
    }
}
