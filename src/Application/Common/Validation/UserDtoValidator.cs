namespace DeveloperStore.Application.Common.Validation;

using DeveloperStore.Application.Users.Dtos;
using FluentValidation;

public class UserDtoValidator : AbstractValidator<UserDto>
{
    public UserDtoValidator()
    {
        RuleFor(u => u.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(u => u.Username)
            .NotEmpty();

        RuleFor(u => u.Password)
            .NotEmpty()
            .MinimumLength(6);

        RuleFor(u => u.Name.FirstName)
            .NotEmpty();

        RuleFor(u => u.Name.LastName)
            .NotEmpty();

        RuleFor(u => u.Address.City)
            .NotEmpty();
    }
}


