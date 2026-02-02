using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
namespace OutletRentalCars.Infrastructure.Persistence.MySQL.Configurations;
public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id)
            .ValueGeneratedNever();
        builder.Property(v => v.LicensePlate)
            .IsRequired()
            .HasMaxLength(20);
        builder.HasIndex(v => v.LicensePlate)
            .IsUnique();
        builder.Property(v => v.VehicleTypeId)
            .IsRequired();
        builder.Property(v => v.CurrentLocationId)
            .IsRequired();
        builder.Property(v => v.Status)
            .IsRequired()
            .HasConversion<string>();
        builder.Property(v => v.CreatedAt)
            .IsRequired();
        builder.Property(v => v.UpdatedAt)
            .IsRequired();
        builder.Ignore(v => v.DomainEvents);
        builder.Property<List<Guid>>("_enabledMarketIds")
            .HasColumnName("EnabledMarketIds")
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Guid.Parse)
                    .ToList())
            .HasColumnType("TEXT");
    }
}