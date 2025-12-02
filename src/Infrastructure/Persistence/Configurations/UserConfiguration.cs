namespace DeveloperStore.Infrastructure.Persistence.Configurations;

using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasColumnName("id");

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .IsRequired();

        builder.Property(u => u.Username)
            .HasColumnName("username")
            .IsRequired();

        builder.Property(u => u.Password)
            .HasColumnName("password")
            .IsRequired();

        builder.Property(u => u.Phone)
            .HasColumnName("phone");

        builder.Property(u => u.Status)
            .HasColumnName("status")
            .HasConversion<string>();

        builder.Property(u => u.Role)
            .HasColumnName("role")
            .HasConversion<string>();

        builder.OwnsOne(
            u => u.Name,
            name =>
            {
                name.Property(n => n.FirstName)
                    .HasColumnName("firstname");

                name.Property(n => n.LastName)
                    .HasColumnName("lastname");
            });

        builder.OwnsOne(
            u => u.Address,
            address =>
            {
                address.Property(a => a.City)
                    .HasColumnName("city");

                address.Property(a => a.Street)
                    .HasColumnName("street");

                address.Property(a => a.Number)
                    .HasColumnName("number");

                address.Property(a => a.Zipcode)
                    .HasColumnName("zipcode");

                address.OwnsOne(
                    a => a.Geolocation,
                    geo =>
                    {
                        geo.Property(g => g.Lat)
                            .HasColumnName("lat");

                        geo.Property(g => g.Long)
                            .HasColumnName("long");
                    });
            });
    }
}


