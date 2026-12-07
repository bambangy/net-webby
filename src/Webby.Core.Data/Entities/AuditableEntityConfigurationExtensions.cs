using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Webby.Core.Data.Entities
{
    public static class AuditableEntityConfigurationExtensions
    {
        /// <summary>
        /// Maps the <see cref="IAuditableEntity"/>/<see cref="ISoftDeleteEntity"/> columns shared by
        /// every auditable entity, so each <c>IEntityTypeConfiguration</c> doesn't retype them.
        /// </summary>
        public static EntityTypeBuilder<TEntity> ConfigureAuditableProperties<TEntity>(this EntityTypeBuilder<TEntity> builder)
            where TEntity : class, IAuditableEntity, ISoftDeleteEntity
        {
            builder.Property(e => e.CreatedTime).IsRequired();
            builder.Property(e => e.CreatedBy).HasMaxLength(256).IsRequired();
            builder.Property(e => e.LastUpdateTime);
            builder.Property(e => e.LastUpdatedBy).HasMaxLength(256);

            builder.Property(e => e.DeletedTime);
            builder.Property(e => e.DeletedBy).HasMaxLength(256);
            builder.Property(e => e.DeleteReason).HasMaxLength(512);

            return builder;
        }
    }
}
