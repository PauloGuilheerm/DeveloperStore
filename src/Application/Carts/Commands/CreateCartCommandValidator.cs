using DeveloperStore.Application.Common.Validation;
using FluentValidation;

namespace DeveloperStore.Application.Carts.Commands;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(c => c.Cart)
            .SetValidator(new CartDtoValidator());
    }
}


