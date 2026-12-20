using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class EquipmentConfiguration
    : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("equipment", table =>
        {
            table.HasCheckConstraint(
                "ck_equipment_status",
                "status IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "ck_equipment_operating_hours",
                "operating_hours >= 0");

            table.HasCheckConstraint(
                "ck_equipment_purchase_cost",
                "purchase_cost IS NULL OR purchase_cost >= 0");
        });

        builder.ConfigureAudit();

        builder.Property(x => x.CategoryId)
            .HasColumnName("category_id");

        builder.Property(x => x.AssetCode)
            .HasColumnName("asset_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.SerialNumber)
            .HasColumnName("serial_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Manufacturer)
            .HasColumnName("manufacturer")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Model)
            .HasColumnName("model")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .HasDefaultValue(EquipmentStatus.Operational);

        builder.Property(x => x.PurchaseDate)
            .HasColumnName("purchase_date")
            .HasColumnType("date");

        builder.Property(x => x.PurchaseCost)
            .HasColumnName("purchase_cost")
            .HasPrecision(12, 2);

        builder.Property(x => x.OperatingHours)
            .HasColumnName("operating_hours")
            .HasPrecision(12, 2);

        builder.HasIndex(x => x.AssetCode)
            .IsUnique();

        builder.HasIndex(x => x.SerialNumber)
            .IsUnique();

        builder.HasIndex(x => new
        {
            x.CategoryId,
            x.Status
        });

        builder.HasIndex(x => x.Status);

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Equipment)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}