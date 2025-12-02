namespace DeveloperStore.Infrastructure.Persistence.Configurations;

using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("sales");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.SaleNumber)
            .HasColumnName("sale_number")
            .IsRequired();

        builder.Property(s => s.Date)
            .HasColumnName("date");

        builder.Property(s => s.CustomerId)
            .HasColumnName("customer_id");

        builder.Property(s => s.CustomerName)
            .HasColumnName("customer_name")
            .IsRequired();

        builder.Property(s => s.BranchId)
            .HasColumnName("branch_id");

        builder.Property(s => s.BranchName)
            .HasColumnName("branch_name")
            .IsRequired();

        builder.Property(s => s.TotalAmount)
            .HasColumnName("total_amount")
            .HasColumnType("numeric(18,2)");

        builder.Property(s => s.Status)
            .HasColumnName("status")
            .HasConversion<string>();

        builder.Ignore(s => s.DomainEvents);

        builder.OwnsMany(
            s => s.Items,
            items =>
            {
                items.ToTable("sale_items");

                items.WithOwner().HasForeignKey("sale_id");

                items.Property<int>("id")
                    .ValueGeneratedOnAdd();

                items.HasKey("id");

                items.Property(i => i.ProductId)
                    .HasColumnName("product_id");

                items.Property(i => i.ProductName)
                    .HasColumnName("product_name")
                    .IsRequired();

                items.Property(i => i.UnitPrice)
                    .HasColumnName("unit_price")
                    .HasColumnType("numeric(18,2)");

                items.Property(i => i.Quantity)
                    .HasColumnName("quantity");

                items.Property(i => i.DiscountPercentage)
                    .HasColumnName("discount_percentage")
                    .HasColumnType("numeric(5,4)");

                items.Property(i => i.LineTotal)
                    .HasColumnName("line_total")
                    .HasColumnType("numeric(18,2)");
            });

        builder.HasIndex(s => s.Date);
        builder.HasIndex(s => s.CustomerId);
        builder.HasIndex(s => s.BranchId);
    }
}



