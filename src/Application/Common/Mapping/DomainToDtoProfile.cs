namespace DeveloperStore.Application.Common.Mapping;

using AutoMapper;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Application.Users.Dtos;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.ValueObjects;

public class DomainToDtoProfile : Profile
{
    public DomainToDtoProfile()
    {
        CreateMap<Product, ProductDto>();
        CreateMap<Rating, RatingDto>();

        CreateMap<ProductDto, Product>()
            .ConstructUsing(src => new Product(
                src.Title,
                src.Price,
                src.Description,
                src.Category,
                src.Image,
                new Rating(src.Rating.Rate, src.Rating.Count)));

        CreateMap<RatingDto, Rating>()
            .ConstructUsing(src => new Rating(src.Rate, src.Count));

        CreateMap<Cart, CartDto>()
            .ForMember(d => d.Products, opt => opt.MapFrom(s => s.Products));

        CreateMap<CartItem, CartItemDto>();

        CreateMap<CartDto, Cart>()
            .ConstructUsing(src => new Cart(
                src.UserId,
                src.Date,
                src.Products.Select(p => new CartItem(p.ProductId, p.Quantity))))
            .ForMember(d => d.Products, opt => opt.Ignore());

        CreateMap<CartItemDto, CartItem>()
            .ConstructUsing(src => new CartItem(src.ProductId, src.Quantity));

        // Sales
        CreateMap<SaleItem, SaleItemDto>();
        CreateMap<Sale, SaleDto>()
            .ForMember(d => d.IsCancelled, opt => opt.MapFrom(s => s.IsCancelled));

        CreateMap<User, UserDto>();
        CreateMap<Name, NameDto>()
            .ForMember(d => d.FirstName, opt => opt.MapFrom(s => s.FirstName))
            .ForMember(d => d.LastName, opt => opt.MapFrom(s => s.LastName));

        CreateMap<Address, AddressDto>();
        CreateMap<Geolocation, GeolocationDto>();

        CreateMap<UserDto, User>()
            .ConstructUsing(src => new User(
                src.Email,
                src.Username,
                src.Password,
                new Name(src.Name.FirstName, src.Name.LastName),
                new Address(
                    src.Address.City,
                    src.Address.Street,
                    src.Address.Number,
                    src.Address.Zipcode,
                    new Geolocation(src.Address.Geolocation.Lat, src.Address.Geolocation.Long)),
                src.Phone,
                src.Status,
                src.Role));

        CreateMap<NameDto, Name>()
            .ConstructUsing(src => new Name(src.FirstName, src.LastName));

        CreateMap<AddressDto, Address>()
            .ConstructUsing(src => new Address(
                src.City,
                src.Street,
                src.Number,
                src.Zipcode,
                new Geolocation(src.Geolocation.Lat, src.Geolocation.Long)));

        CreateMap<GeolocationDto, Geolocation>()
            .ConstructUsing(src => new Geolocation(src.Lat, src.Long));
    }
}


