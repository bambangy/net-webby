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
            // Concurrency token: SaveChanges compares the value this row was loaded with against
            // what is currently in the database and throws DbUpdateConcurrencyException on a
            // mismatch, so two writers can't silently clobber each other's update.
            builder.Property(e => e.LastUpdateTime).IsConcurrencyToken();
            builder.Property(e => e.LastUpdatedBy).HasMaxLength(256);

            builder.Property(e => e.DeletedTime);
            builder.Property(e => e.DeletedBy).HasMaxLength(256);
            builder.Property(e => e.DeleteReason).HasMaxLength(512);

            return builder;
        }
    }
}
