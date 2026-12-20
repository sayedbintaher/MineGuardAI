using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class WorkOrderActivityConfiguration
    : IEntityTypeConfiguration<WorkOrderActivity>
{
    public void Configure(
        EntityTypeBuilder<WorkOrderActivity> builder)
    {
        builder.ToTable("work_order_activities", table =>
        {
            table.HasCheckConstraint(
                "ck_activities_previous_status",
                """
                previous_status IS NULL
                OR previous_status IN (1, 2, 3, 4, 5)
                """);

            table.HasCheckConstraint(
                "ck_activities_new_status",
                "new_status IN (1, 2, 3, 4, 5)");
        });

        builder.ConfigureBaseEntity();

        builder.Property(x => x.WorkOrderId)
            .HasColumnName("work_order_id");

        builder.Property(x => x.PreviousStatus)
            .HasColumnName("previous_status")
            .HasColumnType("integer");

        builder.Property(x => x.NewStatus)
            .HasColumnName("new_status")
            .HasConversion<int>();

        builder.Property(x => x.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.CreatedBy)
            .HasColumnName("created_by");

        builder.HasIndex(x => new
        {
            x.WorkOrderId,
            x.CreatedAt
        });

        builder.HasOne(x => x.WorkOrder)
            .WithMany(x => x.Activities)
            .HasForeignKey(x => x.WorkOrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}