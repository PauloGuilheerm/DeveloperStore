namespace DeveloperStore.UnitTests;

public class ValidacoesDtoTests
{
    [Fact]
    public void deve_validar_productdto_valido()
    {
        var dto = new DeveloperStore.Application.Products.Dtos.ProductDto
        {
            Title = "Produto 1",
            Price = 10,
            Description = "desc",
            Category = "cat",
            Image = "img",
            Rating = new DeveloperStore.Application.Products.Dtos.RatingDto { Rate = 4, Count = 10 }
        };

        var validator = new DeveloperStore.Application.Common.Validation.ProductDtoValidator();

        var result = validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void nao_deve_validar_userdto_com_email_invalido_ou_senha_curta()
    {
        var dto = new DeveloperStore.Application.Users.Dtos.UserDto
        {
            Email = "invalido",
            Username = "user",
            Password = "123",
            Name = new DeveloperStore.Application.Users.Dtos.NameDto { FirstName = "", LastName = "" },
            Address = new DeveloperStore.Application.Users.Dtos.AddressDto { City = "" }
        };

        var validator = new DeveloperStore.Application.Common.Validation.UserDtoValidator();

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
    }
}