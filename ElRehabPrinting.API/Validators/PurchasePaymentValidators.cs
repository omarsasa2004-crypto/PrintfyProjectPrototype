using ElRehabPrinting.API.DTOs.Payments;
using ElRehabPrinting.API.DTOs.Purchases;
using FluentValidation;

namespace ElRehabPrinting.API.Validators
{
    public class CreatePurchaseValidator : AbstractValidator<CreatePurchaseDto>
    {
        public CreatePurchaseValidator()
        {
            RuleFor(x => x.InventoryItemId).GreaterThan(0);
            RuleFor(x => x.QuantityPurchased).GreaterThan(0);
            RuleFor(x => x.UnitCost).GreaterThan(0);

            RuleFor(x => x.PurchasedDate)
                .Must(d => d <= (DateTime.UtcNow))
                .WithMessage("Purchase date cannot be in the future.");

            RuleFor(x => x.InvoiceNumber).MaximumLength(100);
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }

    public class CreatePaymentValidator : AbstractValidator<CreatePaymentDto>
    {
        public CreatePaymentValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(50);
        }
    }

    public class MarkFailedValidator : AbstractValidator<MarkFailedDto>
    {
        public MarkFailedValidator()
        {
            RuleFor(x => x.FailureReason).NotEmpty().MaximumLength(500);
        }
    }
}
