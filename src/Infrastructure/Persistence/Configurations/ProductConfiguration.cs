namespace DeveloperStore.Infrastructure.Persistence.Configurations;

using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Title)
            .HasColumnName("title")
            .IsRequired();

        builder.Property(p => p.Price)
            .HasColumnName("price")
            .HasColumnType("numeric(18,2)");

        builder.Property(p => p.Description)
            .HasColumnName("description");

        builder.Property(p => p.Category)
            .HasColumnName("category")
            .IsRequired();

        builder.Property(p => p.Image)
            .HasColumnName("image");

        builder.OwnsOne(
            p => p.Rating,
            rating =>
            {
                rating.Property(r => r.Rate)
                    .HasColumnName("rate");

                rating.Property(r => r.Count)
                    .HasColumnName("count");

                rating.WithOwner();
            });
    }
}


