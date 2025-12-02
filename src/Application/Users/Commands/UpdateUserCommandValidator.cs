using DeveloperStore.Application.Common.Validation;
using FluentValidation;

namespace DeveloperStore.Application.Users.Commands;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(c => c.Id)
            .GreaterThan(0);

        RuleFor(c => c.User)
            .SetValidator(new UserDtoValidator());
    }
}


