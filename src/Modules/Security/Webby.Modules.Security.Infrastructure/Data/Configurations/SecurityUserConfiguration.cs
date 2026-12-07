using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Webby.Core.Data.Entities;
using Webby.Modules.Security.Domain.Entities;
using Webby.Modules.Security.Shared;

namespace Webby.Modules.Security.Infrastructure.Data.Configurations
{
    public class SecurityUserConfiguration : IEntityTypeConfiguration<SecurityUser>
    {
        public void Configure(EntityTypeBuilder<SecurityUser> builder)
        {
            builder.ToTable("users");
            builder.ConfigureIdField();
            builder.ConfigureAuditableProperties();

            builder.Property(u => u.UserName).HasMaxLength(256).IsRequired();
            builder.Property(u => u.NormalizedUserName).HasMaxLength(256).IsRequired();
            builder.HasIndex(u => u.NormalizedUserName).IsUnique();

            builder.Property(u => u.PasswordHash).IsRequired();
            builder.Property(u => u.PasswordSalt).IsRequired();

            builder.Property(u => u.Status)
                .HasConversion(status => status.Value, value => UserStatus.FromValue(value))
                .HasMaxLength(20)
                .IsRequired();
        }
    }
}
