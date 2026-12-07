namespace Webby.Core.Contract.Theming
{
    public interface IThemeService
    {
        Task<string> GetActiveThemeNameAsync(CancellationToken ct = default);
    }
}
