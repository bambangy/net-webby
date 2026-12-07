using Webby.Core.Shared.Enums;

namespace Webby.Core.Shared
{
    public interface IErrorState
    {
        ErrorCode Code { get; set; }
        string Message { get; set; }
        string? FriendlyMessage { get; set; }
    }

    public sealed class ErrorState : IErrorState
    {
        public required ErrorCode Code { get; set; }
        public required string Message { get; set; }
        public string? FriendlyMessage { get; set; }

        public static ErrorState Make(ErrorCode code, string message, string? friendlyMessage) => new() { Code = code, Message = message, FriendlyMessage = friendlyMessage };
        public static ErrorState Make(ErrorCode code, string message) => new() { Code = code, Message = message };
        public static ErrorState Make(ErrorCode code, Exception ex)
        {
            var message = ex.InnerException is not null
                ? $"{ex.Message} -> {ex.InnerException.Message}"
                : ex.Message;

            return new ErrorState { Code = code, Message = message, FriendlyMessage = ex.Message };
        }
    }
}
