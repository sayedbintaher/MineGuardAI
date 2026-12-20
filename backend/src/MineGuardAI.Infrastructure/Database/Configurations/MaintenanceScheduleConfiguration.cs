using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class MaintenanceScheduleConfiguration
    : IEntityTypeConfiguration<MaintenanceSchedule>
{
    public void Configure(
        EntityTypeBuilder<MaintenanceSchedule> builder)
    {
        builder.ToTable("maintenance_schedules", table =>
        {
            table.HasCheckConstraint(
                "ck_schedules_interval",
                "interval_days > 0");

            table.HasCheckConstraint(
                "ck_schedules_dates",
                """
                last_maintenance_date IS NULL
                OR next_maintenance_date > last_maintenance_date
                """);
        });

        builder.ConfigureAudit();

        builder.Property(x => x.EquipmentId)
            .HasColumnName("equipment_id");

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(2000);

        builder.Property(x => x.IntervalDays)
            .HasColumnName("interval_days");

        builder.Property(x => x.LastMaintenanceDate)
            .HasColumnName("last_maintenance_date")
            .HasColumnType("date");

        builder.Property(x => x.NextMaintenanceDate)
            .HasColumnName("next_maintenance_date")
            .HasColumnType("date");

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.HasIndex(x => new
        {
            x.IsActive,
            x.NextMaintenanceDate
        });

        builder.HasOne(x => x.Equipment)
            .WithMany(x => x.MaintenanceSchedules)
            .HasForeignKey(x => x.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}