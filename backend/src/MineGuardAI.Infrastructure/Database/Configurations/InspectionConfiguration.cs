using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class InspectionConfiguration
    : IEntityTypeConfiguration<Inspection>
{
    public void Configure(EntityTypeBuilder<Inspection> builder)
    {
        builder.ToTable("inspections", table =>
        {
            table.HasCheckConstraint(
                "ck_inspections_condition",
                "condition IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "ck_inspections_operating_hours",
                "operating_hours >= 0");

            table.HasCheckConstraint(
                "ck_inspections_vibration",
                "vibration_level IS NULL OR vibration_level >= 0");
        });

        builder.ConfigureAudit();

        builder.Property(x => x.EquipmentId)
            .HasColumnName("equipment_id");

        builder.Property(x => x.TechnicianId)
            .HasColumnName("technician_id");

        builder.Property(x => x.InspectionDate)
            .HasColumnName("inspection_date")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.OperatingHours)
            .HasColumnName("operating_hours")
            .HasPrecision(12, 2);

        builder.Property(x => x.Temperature)
            .HasColumnName("temperature")
            .HasPrecision(7, 2);

        builder.Property(x => x.VibrationLevel)
            .HasColumnName("vibration_level")
            .HasPrecision(10, 3);

        builder.Property(x => x.Condition)
            .HasColumnName("condition")
            .HasConversion<int>();

        builder.Property(x => x.Findings)
            .HasColumnName("findings")
            .HasMaxLength(4000)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.EquipmentId,
            x.InspectionDate
        });

        builder.HasIndex(x => x.TechnicianId);

        builder.HasOne(x => x.Equipment)
            .WithMany(x => x.Inspections)
            .HasForeignKey(x => x.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Technician)
            .WithMany(x => x.Inspections)
            .HasForeignKey(x => x.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}