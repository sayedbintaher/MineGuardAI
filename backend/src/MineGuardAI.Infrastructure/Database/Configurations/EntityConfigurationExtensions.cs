using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations
{
    internal static class EntityConfigurationExtensions
    {
        public static void ConfigureBaseEntity<TEntity>(this EntityTypeBuilder<TEntity> builder) where TEntity : BaseEntity
        {
            builder.HasKey(x => x.Id);
            
            builder.Property(x => x.Id)
                   .HasColumnName("id")
                   .ValueGeneratedNever();
        }

        public static void ConfigureAudit<TEntity>(this EntityTypeBuilder<TEntity> builder) where TEntity : AuditableEntity
        {
            builder.ConfigureBaseEntity();

            builder.Property(x => x.CreatedAt)
                   .HasColumnName("created_at")
                   .HasColumnType("timestamp with time zone")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP")
                   .IsRequired();
            
            builder.Property(x => x.CreatedBy)
                   .HasColumnName("created_by")
                   .IsRequired();
            
            builder.Property(x => x.UpdatedAt)
                   .HasColumnName("updated_at")
                   .HasColumnType("timestamp with time zone");
            
            builder.Property(x => x.UpdatedBy)
                   .HasColumnName("updated_by");
            
            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(x => x.UpdatedBy)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}