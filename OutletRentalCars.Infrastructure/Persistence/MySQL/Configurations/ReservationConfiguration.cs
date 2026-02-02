using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Infrastructure.Persistence.MySQL.Configurations;
public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .ValueGeneratedNever();
        builder.Property(r => r.VehicleId)
            .IsRequired();
        builder.HasIndex(r => r.VehicleId);
        builder.Property(r => r.PickupLocationId)
            .IsRequired();
        builder.Property(r => r.ReturnLocationId)
            .IsRequired();
        builder.OwnsOne(r => r.DateRange, dateRange =>
        {
            dateRange.Property(d => d.StartDate)
                .HasColumnName("StartDate")
                .IsRequired();
            dateRange.Property(d => d.EndDate)
                .HasColumnName("EndDate")
                .IsRequired();
        });
        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<string>();
        builder.Property(r => r.CustomerName)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(r => r.CustomerEmail)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(r => r.TotalPrice)
            .IsRequired()
            .HasPrecision(10, 2);
        builder.Property(r => r.CreatedAt)
            .IsRequired();
        builder.Property(r => r.UpdatedAt)
            .IsRequired();
        builder.Ignore(r => r.DomainEvents);
    }
}