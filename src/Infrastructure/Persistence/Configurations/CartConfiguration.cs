namespace DeveloperStore.Infrastructure.Persistence.Configurations;

using DeveloperStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("carts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.UserId)
            .HasColumnName("user_id");

        builder.Property(c => c.Date)
            .HasColumnName("date");

        builder.OwnsMany(
            c => c.Products,
            products =>
            {
                products.ToTable("cart_items");

                products.WithOwner().HasForeignKey("cart_id");

                products.Property<int>("id")
                    .ValueGeneratedOnAdd();

                products.HasKey("id");

                products.Property(p => p.ProductId)
                    .HasColumnName("product_id");

                products.Property(p => p.Quantity)
                    .HasColumnName("quantity");
            });
    }
}


