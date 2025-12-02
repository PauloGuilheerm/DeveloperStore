using DeveloperStore.Application.Common.Validation;
using DeveloperStore.Application.Sales.Dtos;
using FluentValidation.TestHelper;

namespace DeveloperStore.UnitTests.Sales;

public class SaleDtoValidatorTests
{
    private readonly SaleDtoValidator _validator = new();

    private SaleDto CreateValidSaleDto()
    {
        return new SaleDto
        {
            SaleNumber = "S0001",
            Date = DateTime.UtcNow,
            CustomerId = 1,
            CustomerName = "Customer Test",
            BranchId = 1,
            BranchName = "Branch Test",
            Items = new List<SaleItemDto>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Product",
                    UnitPrice = 100,
                    Quantity = 5
                }
            }
        };
    }

    [Fact]
    public void deve_validar_venda_valida()
    {
        var dto = CreateValidSaleDto();
        var result = _validator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void deve_falhar_quando_customer_id_invalido()
    {
        var dto = CreateValidSaleDto();
        dto.CustomerId = 0;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(s => s.CustomerId);
    }

    [Fact]
    public void deve_falhar_quando_customer_name_vazio()
    {
        var dto = CreateValidSaleDto();
        dto.CustomerName = string.Empty;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(s => s.CustomerName);
    }

    [Fact]
    public void deve_falhar_quando_branch_id_invalido()
    {
        var dto = CreateValidSaleDto();
        dto.BranchId = -1;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(s => s.BranchId);
    }

    [Fact]
    public void deve_falhar_quando_items_vazio()
    {
        var dto = CreateValidSaleDto();
        dto.Items = new List<SaleItemDto>();
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(s => s.Items);
    }

    [Fact]
    public void deve_falhar_quando_quantity_maior_que_vinte()
    {
        var dto = CreateValidSaleDto();
        dto.Items[0].Quantity = 21;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Fact]
    public void deve_falhar_quando_quantity_zero()
    {
        var dto = CreateValidSaleDto();
        dto.Items[0].Quantity = 0;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
    }

    [Fact]
    public void deve_falhar_quando_product_id_invalido()
    {
        var dto = CreateValidSaleDto();
        dto.Items[0].ProductId = 0;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor("Items[0].ProductId");
    }

    [Fact]
    public void deve_falhar_quando_unit_price_negativo()
    {
        var dto = CreateValidSaleDto();
        dto.Items[0].UnitPrice = -1;
        var result = _validator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor("Items[0].UnitPrice");
    }
}


