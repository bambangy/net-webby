namespace Webby.Core.Data.Entities
{
    public interface IAuditableEntity : IEntity
    {
        DateTime CreatedTime { get; set; }
        string CreatedBy { get; set; }
        DateTime? LastUpdateTime { get; set; }
        string? LastUpdatedBy { get; set; }
    }

    public abstract class AuditableEntity : Entity, IAuditableEntity, ISoftDeleteEntity
    {
        public DateTime CreatedTime { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? LastUpdateTime { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTime? DeletedTime { get; set; }
        public string? DeletedBy { get; set; }
        public string? DeleteReason { get; set; }
    }
}
