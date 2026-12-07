namespace Webby.Core.Contract.Security
{
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        Guid? UserId { get; }
        string? UserName { get; }
    }
}
