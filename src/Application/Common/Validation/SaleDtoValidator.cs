namespace DeveloperStore.Application.Common.Validation;

using DeveloperStore.Application.Sales.Dtos;
using FluentValidation;

public class SaleDtoValidator : AbstractValidator<SaleDto>
{
    public SaleDtoValidator()
    {
        RuleFor(s => s.CustomerId)
            .GreaterThan(0)
            .WithMessage("CustomerId must be greater than 0");

        RuleFor(s => s.CustomerName)
            .NotEmpty()
            .WithMessage("CustomerName is required");

        RuleFor(s => s.BranchId)
            .GreaterThan(0)
            .WithMessage("BranchId must be greater than 0");

        RuleFor(s => s.BranchName)
            .NotEmpty()
            .WithMessage("BranchName is required");

        RuleFor(s => s.SaleNumber)
            .NotEmpty()
            .WithMessage("SaleNumber is required");

        RuleFor(s => s.Items)
            .NotEmpty()
            .WithMessage("Sale must have at least one item");

        RuleForEach(s => s.Items)
            .ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId)
                    .GreaterThan(0)
                    .WithMessage("ProductId must be greater than 0");

                item.RuleFor(i => i.ProductName)
                    .NotEmpty()
                    .WithMessage("ProductName is required");

                item.RuleFor(i => i.Quantity)
                    .GreaterThan(0)
                    .WithMessage("Quantity must be greater than 0")
                    .LessThanOrEqualTo(20)
                    .WithMessage("Quantity cannot exceed 20 items per product");

                item.RuleFor(i => i.UnitPrice)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("UnitPrice must be greater than or equal to 0");
            });
    }
}


