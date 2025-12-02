namespace DeveloperStore.Application.Common.Validation;

using DeveloperStore.Application.Carts.Dtos;
using FluentValidation;

public class CartDtoValidator : AbstractValidator<CartDto>
{
    public CartDtoValidator()
    {
        RuleFor(c => c.UserId)
            .GreaterThan(0);

        RuleForEach(c => c.Products)
            .ChildRules(p =>
            {
                p.RuleFor(x => x.ProductId).GreaterThan(0);
                p.RuleFor(x => x.Quantity).GreaterThan(0);
            });
    }
}


