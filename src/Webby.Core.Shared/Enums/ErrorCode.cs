namespace Webby.Core.Shared.Enums
{
    public sealed class ErrorCode : SmartEnum<ErrorCode>
    {
        public ErrorCode(string value) : base(value)
        {
        }

        public static readonly ErrorCode UnhandledError = new ErrorCode("GEN_UNKNOWN");
        public static readonly ErrorCode InvalidCredentials = new ErrorCode("GEN_INVALID_CREDENTIALS");
        public static readonly ErrorCode UserDisabled = new ErrorCode("GEN_USER_DISABLED");

        // General
        public static readonly ErrorCode InternalServerError = new("GEN_INTERNAL_SERVER_ERROR");
        public static readonly ErrorCode BadRequest = new("GEN_BAD_REQUEST");
        public static readonly ErrorCode ValidationFailed = new("GEN_VALIDATION_FAILED");

        // Data
        public static readonly ErrorCode DataNotFound = new("DATA_NOT_FOUND");
        public static readonly ErrorCode DataDuplicate = new("DATA_DUPLICATE");
        public static readonly ErrorCode DataStale = new("DATA_STALE");
        public static readonly ErrorCode DataConflict = new("DATA_CONFLICT");
        public static readonly ErrorCode DataInUse = new("DATA_IN_USE");

        // Authentication
        public static readonly ErrorCode Unauthorized = new("AUTH_UNAUTHORIZED");
        public static readonly ErrorCode AccountLocked = new("AUTH_ACCOUNT_LOCKED");
        public static readonly ErrorCode AccountDisabled = new("AUTH_ACCOUNT_DISABLED");

        // Eligibility
        public static readonly ErrorCode Forbidden = new("ELIG_FORBIDDEN");
        public static readonly ErrorCode NotEligible = new("ELIG_NOT_ELIGIBLE");
    }
}
