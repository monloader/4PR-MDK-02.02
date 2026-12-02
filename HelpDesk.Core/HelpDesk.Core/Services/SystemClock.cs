using HelpDesk.Core.Abstractions;

namespace HelpDesk.Core.Services;

public sealed class SystemClock : IClock
{
    public static readonly SystemClock Instance = new();

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
