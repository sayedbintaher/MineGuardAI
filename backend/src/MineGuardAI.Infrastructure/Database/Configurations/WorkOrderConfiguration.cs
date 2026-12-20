using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class WorkOrderConfiguration
    : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.ToTable("work_orders", table =>
        {
            table.HasCheckConstraint(
                "ck_work_orders_status",
                "status IN (1, 2, 3, 4, 5)");

            table.HasCheckConstraint(
                "ck_work_orders_priority",
                "priority IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "ck_work_orders_type",
                "type IN (1, 2, 3)");

            table.HasCheckConstraint(
                "ck_work_orders_estimated_cost",
                "estimated_cost IS NULL OR estimated_cost >= 0");

            table.HasCheckConstraint(
                "ck_work_orders_actual_cost",
                "actual_cost IS NULL OR actual_cost >= 0");

            table.HasCheckConstraint(
                "ck_work_orders_completion_date",
                """
                completed_at IS NULL OR
                (started_at IS NOT NULL AND
                 completed_at >= started_at)
                """);

            table.HasCheckConstraint(
                "ck_work_orders_assignment",
                """
                status NOT IN (2, 3, 4)
                OR technician_id IS NOT NULL
                """);

            table.HasCheckConstraint(
                "ck_work_orders_started",
                """
                status NOT IN (3, 4)
                OR started_at IS NOT NULL
                """);

            table.HasCheckConstraint(
                "ck_work_orders_completed",
                """
                status <> 4 OR
                (completed_at IS NOT NULL
                 AND actual_cost IS NOT NULL)
                """);

            table.HasCheckConstraint(
                "ck_work_orders_source",
                """
                maintenance_schedule_id IS NULL
                OR ai_recommendation_id IS NULL
                """);
        });

        builder.ConfigureAudit();

        builder.Property(x => x.EquipmentId)
            .HasColumnName("equipment_id");

        builder.Property(x => x.TechnicianId)
            .HasColumnName("technician_id");

        builder.Property(x => x.MaintenanceScheduleId)
            .HasColumnName("maintenance_schedule_id");

        builder.Property(x => x.AIRecommendationId)
            .HasColumnName("ai_recommendation_id");

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasColumnName("type")
            .HasConversion<int>();

        builder.Property(x => x.Priority)
            .HasColumnName("priority")
            .HasConversion<int>()
            .HasDefaultValue(WorkOrderPriority.Medium);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .HasDefaultValue(WorkOrderStatus.Pending);

        builder.Property(x => x.EstimatedCost)
            .HasColumnName("estimated_cost")
            .HasPrecision(12, 2);

        builder.Property(x => x.ActualCost)
            .HasColumnName("actual_cost")
            .HasPrecision(12, 2);

        builder.Property(x => x.ScheduledDate)
            .HasColumnName("scheduled_date")
            .HasColumnType("date");

        builder.Property(x => x.StartedAt)
            .HasColumnName("started_at")
            .HasColumnType("timestamp with time zone");

        builder.Property(x => x.CompletedAt)
            .HasColumnName("completed_at")
            .HasColumnType("timestamp with time zone");

        builder.HasIndex(x => new
        {
            x.EquipmentId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.TechnicianId,
            x.Status
        });

        builder.HasIndex(x => new
        {
            x.Status,
            x.Priority
        });

        builder.HasIndex(x => x.ScheduledDate);

        builder.HasIndex(x => x.CompletedAt);

        builder.HasIndex(x => x.AIRecommendationId)
            .IsUnique();

        builder.HasIndex(x => x.MaintenanceScheduleId)
            .IsUnique()
            .HasFilter(
                """
                maintenance_schedule_id IS NOT NULL
                AND status IN (1, 2, 3)
                """);

        builder.HasOne(x => x.Equipment)
            .WithMany(x => x.WorkOrders)
            .HasForeignKey(x => x.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Technician)
            .WithMany(x => x.WorkOrders)
            .HasForeignKey(x => x.TechnicianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MaintenanceSchedule)
            .WithMany(x => x.WorkOrders)
            .HasForeignKey(x => x.MaintenanceScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AIRecommendation)
            .WithOne(x => x.WorkOrder)
            .HasForeignKey<WorkOrder>(
                x => x.AIRecommendationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}