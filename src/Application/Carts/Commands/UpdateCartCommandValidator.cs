using DeveloperStore.Application.Common.Validation;
using FluentValidation;

namespace DeveloperStore.Application.Carts.Commands;

public class UpdateCartCommandValidator : AbstractValidator<UpdateCartCommand>
{
    public UpdateCartCommandValidator()
    {
        RuleFor(c => c.Id)
            .GreaterThan(0);

        RuleFor(c => c.Cart)
            .SetValidator(new CartDtoValidator());
    }
}


