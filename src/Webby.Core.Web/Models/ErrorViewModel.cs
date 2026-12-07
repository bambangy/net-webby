namespace Webby.Core.Web.Models
{
    public sealed class ErrorViewModel
    {
        public required int StatusCode { get; init; }
        public required string Title { get; init; }
        public required string Message { get; init; }
        public string? RequestId { get; init; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
