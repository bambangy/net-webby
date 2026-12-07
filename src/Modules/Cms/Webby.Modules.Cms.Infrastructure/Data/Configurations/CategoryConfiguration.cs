using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Domain.Entities;

namespace Webby.Modules.Cms.Infrastructure.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("categories");
            builder.ConfigureIdField();
            builder.ConfigureAuditableProperties();

            builder.Property(c => c.Name).HasMaxLength(200).IsRequired();

            builder.Property(c => c.Slug).HasMaxLength(200).IsRequired();
            builder.HasIndex(c => c.Slug).IsUnique();

            builder.Property(c => c.Description).HasMaxLength(1000);
        }
    }
}
