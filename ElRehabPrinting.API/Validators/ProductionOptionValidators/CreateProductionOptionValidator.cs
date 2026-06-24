using ElRehabPrinting.API.DTOs.Products;
using FluentValidation;

namespace ElRehabPrinting.API.Validators.ProductionOptionValidators
{
    public class CreateProductOptionValidator : AbstractValidator<CreateProductOptionDto>
    {
        public CreateProductOptionValidator()
        {
            RuleFor(x => x.GroupName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.OptionName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Price_Modifier).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
        }
    }
}
