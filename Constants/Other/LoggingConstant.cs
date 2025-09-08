namespace Tasks.Poc.Contracts.Constants.Other;

public static class LoggingConstant
{
    public const string MachineName = nameof(MachineName);
    public const string UserId = nameof(UserId);
    public const string Environment = nameof(Environment);
    public const string ProcessId = nameof(ProcessId);
    public const string RequestId = nameof(RequestId);
    public const string RequestPath = nameof(RequestPath);
    public const string RequestMethod = nameof(RequestMethod);
    public const string UserRole = nameof(UserRole);
    public const string UserName = nameof(UserName);
    public const string UserAgent = nameof(UserAgent);
    public const string CorrelationId = nameof(CorrelationId);

    public static readonly string Unknown = nameof(Unknown).ToLowerInvariant();
    public static readonly string None = nameof(None).ToLowerInvariant();
}
