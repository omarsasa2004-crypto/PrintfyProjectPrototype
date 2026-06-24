using ElRehabPrinting.API.DTOs.Products;
using FluentValidation;

namespace ElRehabPrinting.API.Validators.ProductValidators
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(1000);
            RuleFor(x => x.Thumbnail_Price).GreaterThan(0);
        }
    }
}
