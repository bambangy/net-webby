namespace Webby.Core.Data.Entities
{
    public interface ISoftDeleteEntity
    {
        DateTime? DeletedTime { get; set; }
        string? DeletedBy { get; set; }
        string? DeleteReason { get; set; }
    }
}
