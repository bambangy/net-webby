using Webby.Core.Data.Entities;

namespace Webby.Modules.Cms.Domain.Entities
{
    /// <summary>Flat taxonomy a <see cref="Post"/> is filed under.</summary>
    public sealed class Category : AuditableEntity
    {
        public required string Name { get; set; }
        public required string Slug { get; set; }
        public string? Description { get; set; }
    }
}
