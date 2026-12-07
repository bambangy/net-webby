using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Shared;

namespace Webby.Modules.Cms.Domain.Entities
{
    /// <summary>Standalone static content (About, Contact, ...) — no category, no feed.</summary>
    public sealed class Page : AuditableEntity
    {
        public required string Title { get; set; }
        public required string Slug { get; set; }
        public required string Content { get; set; }
        public required ContentStatus Status { get; set; }
        public DateTime? PublishedTime { get; set; }
    }
}
