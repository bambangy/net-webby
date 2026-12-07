using Webby.Core.Shared;

namespace Webby.Modules.Cms.Shared
{
    /// <summary>Shared lifecycle status for every Cms content type (Post, Page).</summary>
    public sealed class ContentStatus : SmartEnum<ContentStatus>
    {
        public ContentStatus(string value) : base(value)
        {
        }

        public static readonly ContentStatus Draft = new("DRAFT");
        public static readonly ContentStatus Published = new("PUBLISHED");
        public static readonly ContentStatus Archived = new("ARCHIVED");
    }
}
