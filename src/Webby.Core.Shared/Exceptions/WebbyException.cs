using Webby.Core.Shared.Enums;

namespace Webby.Core.Shared.Exceptions
{
    /// <summary>
    /// Base type for exceptions a module throws to signal an expected-but-exceptional failure
    /// (bad request, not found, forbidden, etc.) using the same <see cref="ErrorCode"/>/
    /// <see cref="IErrorState"/> vocabulary as <see cref="IResultStatus"/>, so
    /// Webby.Core.Web's <c>WebbyExceptionFilter</c> can translate it into the matching HTTP status
    /// code/response without each module inventing its own exception shape. A module can throw this
    /// directly for an <see cref="ErrorCode"/> that doesn't have its own subclass below, or derive
    /// its own subclass and register a status code for it via
    /// <c>WebbyExceptionFilterOptions.MapStatusCode&lt;TException&gt;</c>.
    /// </summary>
    public class WebbyException : Exception
    {
        public WebbyException(ErrorCode code, string? message = null, string? friendlyMessage = null)
            : base(message ?? friendlyMessage ?? code.Value)
        {
            Code = code;
            FriendlyMessage = friendlyMessage;
        }

        public ErrorCode Code { get; }
        public string? FriendlyMessage { get; }
    }

    /// <summary>Maps to HTTP 400 by <c>WebbyExceptionFilterOptions</c>'s default status-code mapping.</summary>
    public sealed class BadRequestException : WebbyException
    {
        public BadRequestException(string? message = null, string? friendlyMessage = null)
            : base(ErrorCode.BadRequest, message ?? "The request was invalid.", friendlyMessage)
        {
        }
    }

    /// <summary>Maps to HTTP 401 by <c>WebbyExceptionFilterOptions</c>'s default status-code mapping.</summary>
    public sealed class UnauthorizedException : WebbyException
    {
        public UnauthorizedException(string? message = null, string? friendlyMessage = null)
            : base(ErrorCode.Unauthorized, message ?? "Authentication is required to access this resource.", friendlyMessage)
        {
        }
    }

    /// <summary>Maps to HTTP 403 by <c>WebbyExceptionFilterOptions</c>'s default status-code mapping.</summary>
    public sealed class ForbiddenException : WebbyException
    {
        public ForbiddenException(string? message = null, string? friendlyMessage = null)
            : base(ErrorCode.Forbidden, message ?? "You don't have permission to access this resource.", friendlyMessage)
        {
        }
    }

    /// <summary>Maps to HTTP 404 by <c>WebbyExceptionFilterOptions</c>'s default status-code mapping.</summary>
    public sealed class NotFoundException : WebbyException
    {
        public NotFoundException(string? message = null, string? friendlyMessage = null)
            : base(ErrorCode.DataNotFound, message ?? "The requested resource was not found.", friendlyMessage)
        {
        }
    }

    /// <summary>Maps to HTTP 500 by <c>WebbyExceptionFilterOptions</c>'s default status-code mapping.</summary>
    public sealed class InternalServerException : WebbyException
    {
        public InternalServerException(string? message = null, string? friendlyMessage = null)
            : base(ErrorCode.InternalServerError, message ?? "An unexpected error occurred.", friendlyMessage)
        {
        }
    }

    /// <summary>Not mapped by default (add one via <c>MapStatusCode&lt;ValidationException&gt;</c> if a module wants a dedicated status page for it); otherwise falls back to <c>UnhandledStatusCode</c>.</summary>
    public sealed class ValidationException : WebbyException
    {
        public ValidationException(string? message = null, string? friendlyMessage = null)
            : base(ErrorCode.ValidationFailed, message ?? "The submitted data failed validation.", friendlyMessage)
        {
        }
    }
}
