namespace DeveloperStore.Application.Common.Validation;

using DeveloperStore.Application.Products.Dtos;
using FluentValidation;

public class ProductDtoValidator : AbstractValidator<ProductDto>
{
    public ProductDtoValidator()
    {
        RuleFor(p => p.Title)
            .NotEmpty();

        RuleFor(p => p.Price)
            .GreaterThan(0);

        RuleFor(p => p.Category)
            .NotEmpty();

        When(p => p.Rating is not null, () =>
        {
            RuleFor(p => p.Rating.Rate)
                .GreaterThanOrEqualTo(0);

            RuleFor(p => p.Rating.Count)
                .GreaterThanOrEqualTo(0);
        });
    }
}


