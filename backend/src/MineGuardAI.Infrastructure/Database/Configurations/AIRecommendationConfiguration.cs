using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class AIRecommendationConfiguration
    : IEntityTypeConfiguration<AIRecommendation>
{
    public void Configure(
        EntityTypeBuilder<AIRecommendation> builder)
    {
        builder.ToTable("ai_recommendations", table =>
        {
            table.HasCheckConstraint(
                "ck_ai_recommendations_risk",
                "risk_level IN (1, 2, 3, 4)");

            table.HasCheckConstraint(
                "ck_ai_recommendations_priority",
                "suggested_priority IN (1, 2, 3, 4)");
        });

        builder.ConfigureBaseEntity();

        builder.Property(x => x.InspectionId)
            .HasColumnName("inspection_id");

        builder.Property(x => x.RiskLevel)
            .HasColumnName("risk_level")
            .HasConversion<int>();

        builder.Property(x => x.Summary)
            .HasColumnName("summary")
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(x => x.PossibleCauses)
            .HasColumnName("possible_causes")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(x => x.RecommendedActions)
            .HasColumnName("recommended_actions")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(x => x.SuggestedPriority)
            .HasColumnName("suggested_priority")
            .HasConversion<int>();

        builder.Property(x => x.ModelName)
            .HasColumnName("model_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.GeneratedAt)
            .HasColumnName("generated_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.GeneratedBy)
            .HasColumnName("generated_by");

        builder.HasIndex(x => x.InspectionId)
            .IsUnique();

        builder.HasOne(x => x.Inspection)
            .WithOne(x => x.AIRecommendation)
            .HasForeignKey<AIRecommendation>(
                x => x.InspectionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.GeneratedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}