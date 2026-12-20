using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Infrastructure.Database.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("refresh_tokens", table =>
            {
               table.HasCheckConstraint("ck_refresh_tokens_expiration", 
                        "expires_at > created_at");
                
               table.HasCheckConstraint("ck_refresh_tokens_revocation",
                        "revoked_at IS NULL OR revoked_at >= created_at");
            });

            builder.ConfigureBaseEntity();

            builder.Property(x => x.UserId)
                   .HasColumnName("user_id");
            
            builder.Property(x => x.TokenHash)
                   .HasColumnName("token_hash")
                   .HasMaxLength(64)
                   .IsRequired();
            
            builder.Property(x => x.FamilyId)
                   .HasColumnName("family_id");
            
            builder.Property(x => x.CreatedAt)
                   .HasColumnName("created_at")
                   .HasColumnType("timestamp with time zone");
       
            builder.Property(x => x.ExpiresAt)
                   .HasColumnName("expires_at")
                   .HasColumnType("timestamp with time zone");
            
            builder.Property(x => x.RevokedAt)
                   .HasColumnName("revoked_at")
                   .HasColumnType("timestamp with time zone");
            
            builder.Property(x => x.ReplacedByTokenId)
                   .HasColumnName("replace_by_token_id");
            
            builder.HasIndex(x => x.TokenHash)
                   .IsUnique();
            
            builder.HasIndex(x => x.FamilyId);

            builder.HasIndex(x => new
            {
                x.UserId,
                x.ExpiresAt
            });

            builder.HasOne(x => x.User)
                   .WithMany(x => x.RefreshTokens)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ReplacedByToken)
                   .WithMany()
                   .HasForeignKey(x => x.ReplacedByTokenId)
                   .OnDelete(DeleteBehavior.Restrict);  
        }
    }
}