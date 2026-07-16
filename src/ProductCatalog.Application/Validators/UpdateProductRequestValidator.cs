using FluentValidation;
using ProductCatalog.Application.DTOs.Products;

namespace ProductCatalog.Application.Validators;

public sealed class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .MaximumLength(255);

        RuleForEach(x => x.Items)
            .SetValidator(new UpdateItemRequestValidator());
    }
}
