using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Domain.Entities;
using Webby.Modules.Cms.Shared;

namespace Webby.Modules.Cms.Infrastructure.Data.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.ToTable("posts");
            builder.ConfigureIdField();
            builder.ConfigureAuditableProperties();

            builder.Property(p => p.Title).HasMaxLength(256).IsRequired();

            builder.Property(p => p.Slug).HasMaxLength(256).IsRequired();
            builder.HasIndex(p => p.Slug).IsUnique();

            builder.Property(p => p.Excerpt).HasMaxLength(500);
            builder.Property(p => p.Content).IsRequired();

            builder.Property(p => p.Status)
                .HasConversion(status => status.Value, value => ContentStatus.FromValue(value))
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(p => p.CategoryId).HasIdFieldConversion().IsRequired();
            builder.HasOne<Category>()
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Soft reference to a Security module user — see Post.AuthorId; no HasOne/FK here.
            builder.Property(p => p.AuthorId).HasIdFieldConversion().IsRequired();
        }
    }
}
