using DeveloperStore.Application.Common.Validation;
using FluentValidation;

namespace DeveloperStore.Application.Products.Commands;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(c => c.Product)
            .SetValidator(new ProductDtoValidator());
    }
}


