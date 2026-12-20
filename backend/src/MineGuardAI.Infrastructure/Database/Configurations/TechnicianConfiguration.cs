using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations;

public class TechnicianConfiguration
    : IEntityTypeConfiguration<Technician>
{
    public void Configure(EntityTypeBuilder<Technician> builder)
    {
        builder.ToTable("technicians");

        builder.ConfigureAudit();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.Property(x => x.EmployeeCode)
            .HasColumnName("employee_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Specialization)
            .HasColumnName("specialization")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(30);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.HasIndex(x => x.EmployeeCode)
            .IsUnique();

        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.HasOne(x => x.User)
            .WithOne(x => x.Technician)
            .HasForeignKey<Technician>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}