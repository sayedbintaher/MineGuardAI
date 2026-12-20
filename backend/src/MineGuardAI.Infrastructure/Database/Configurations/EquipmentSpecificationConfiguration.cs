using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class EquipmentSpecificationConfiguration
    : IEntityTypeConfiguration<EquipmentSpecification>
{
    public void Configure(
        EntityTypeBuilder<EquipmentSpecification> builder)
    {
        builder.ToTable("equipment_specifications", table =>
        {
            table.HasCheckConstraint(
                "ck_specifications_power",
                "power_rating IS NULL OR power_rating > 0");

            table.HasCheckConstraint(
                "ck_specifications_weight",
                "weight IS NULL OR weight > 0");

            table.HasCheckConstraint(
                "ck_specifications_fuel_type",
                "fuel_type IS NULL OR fuel_type IN (1, 2, 3, 4, 5)");
        });

        builder.ConfigureBaseEntity();

        builder.Property(x => x.EquipmentId)
            .HasColumnName("equipment_id");

        builder.Property(x => x.EngineType)
            .HasColumnName("engine_type")
            .HasMaxLength(100);

        builder.Property(x => x.PowerRating)
            .HasColumnName("power_rating")
            .HasPrecision(12, 2);

        builder.Property(x => x.FuelType)
            .HasColumnName("fuel_type")
            .HasColumnType("integer");

        builder.Property(x => x.Weight)
            .HasColumnName("weight")
            .HasPrecision(12, 2);

        builder.Property(x => x.MaxOperatingTemperature)
            .HasColumnName("max_operating_temperature")
            .HasPrecision(7, 2);

        builder.Property(x => x.AdditionalNotes)
            .HasColumnName("additional_notes")
            .HasMaxLength(2000);

        builder.HasIndex(x => x.EquipmentId)
            .IsUnique();

        builder.HasOne(x => x.Equipment)
            .WithOne(x => x.Specification)
            .HasForeignKey<EquipmentSpecification>(
                x => x.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}