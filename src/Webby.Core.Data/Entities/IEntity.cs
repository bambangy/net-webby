namespace Webby.Core.Data.Entities
{
    public interface IEntity
    {
        IdField Id { get; set; }
    }

    public abstract class Entity : IEntity
    {
        public IdField Id { get; set; }
    }

}
