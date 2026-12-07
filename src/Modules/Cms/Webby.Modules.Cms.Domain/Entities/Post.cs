using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Shared;

namespace Webby.Modules.Cms.Domain.Entities
{
    public sealed class Post : AuditableEntity
    {
        public required string Title { get; set; }
        public required string Slug { get; set; }
        public string? Excerpt { get; set; }
        public required string Content { get; set; }
        public required ContentStatus Status { get; set; }
        public DateTime? PublishedTime { get; set; }

        /// <summary>FK to <see cref="Category"/> — same module/schema, enforced in the database.</summary>
        public required IdField CategoryId { get; set; }

        /// <summary>
        /// Soft reference to a Security module user id. Not a database foreign key: Cms and
        /// Security are separate schemas within the shared database, and modules don't take
        /// cross-schema FK dependencies on each other.
        /// </summary>
        public required IdField AuthorId { get; set; }
    }
}
