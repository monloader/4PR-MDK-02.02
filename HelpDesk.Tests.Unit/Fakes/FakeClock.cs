using HelpDesk.Core.Abstractions;

namespace HelpDesk.Tests.Unit.Fakes;

/// <summary>Управляемое время: тесты не зависят от DateTimeOffset.UtcNow.</summary>
public class FakeClock : IClock
{
    public DateTimeOffset UtcNow { get; set; } = new(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);
}
