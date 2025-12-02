using DeveloperStore.Application.Common.Validation;
using FluentValidation;

namespace DeveloperStore.Application.Products.Commands;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(c => c.Id)
            .GreaterThan(0);

        RuleFor(c => c.Product)
            .SetValidator(new ProductDtoValidator());
    }
}


