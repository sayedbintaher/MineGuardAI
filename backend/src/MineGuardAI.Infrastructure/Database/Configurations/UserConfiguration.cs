using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users", table =>
            {
               table.HasCheckConstraint("ck_users_email_normalized", 
                                        "email = lower(btrim(email))"); 
            });

            builder.ConfigureBaseEntity();

            builder.Property(x => x.FullName)
                   .HasColumnName("full_name")
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(x => x.Email)
                   .HasColumnName("email")
                   .HasMaxLength(254)
                   .IsRequired();
            
            builder.Property(x => x.PasswordHash)
                   .HasColumnName("password_hash")
                   .HasMaxLength(500)
                   .IsRequired();
            
            builder.Property(x => x.RoleId)
                   .HasColumnName("role_id");
            
            builder.Property(x => x.IsActive)
                   .HasColumnName("is_active")
                   .HasDefaultValue(true);
            
            builder.Property(x => x.CreatedAt)
                   .HasColumnName("created_at")
                   .HasColumnType("timestamp with time zone")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            builder.Property(x => x.UpdatedAt)
                   .HasColumnName("updated_at")
                   .HasColumnType("timestamp with time zone");
            
            builder.HasIndex(x => x.Email)
                   .IsUnique();
            
            builder.HasOne(x => x.Role)
                   .WithMany(x => x.Users)
                   .HasForeignKey(x => x.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);  

        }
    }
}