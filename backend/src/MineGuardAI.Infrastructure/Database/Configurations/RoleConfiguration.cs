using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("roles");

            builder.ConfigureBaseEntity();

            builder.Property(x => x.Name)
                   .HasColumnName("name")
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(x => x.Description)
                   .HasColumnName("description")
                   .HasMaxLength(250);

            builder.HasIndex(x => x.Name)
                   .IsUnique();

            builder.HasData(
                new
                {
                    Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000001"),
                    Name = "Admin",
                    Description = "System administrator"
                },
                new
                {
                    Id = Guid.Parse(
                    "00000000-0000-0000-0000-000000000002"),
                    Name = "Supervisor",
                    Description = "Maintenance supervisor"
                },
                new
                {
                    Id = Guid.Parse(
                        "00000000-0000-0000-0000-000000000003"),
                    Name = "Technician",
                    Description = "Maintenance technician"
                }
            );
        }
    }
}