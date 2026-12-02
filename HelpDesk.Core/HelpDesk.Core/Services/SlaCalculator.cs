using HelpDesk.Core.Domain;

namespace HelpDesk.Core.Services;

/// <summary>
/// Расчёт планового срока решения заявки (SLA) от момента создания.
/// Critical — 4 ч, High — 8 ч, Normal — 24 ч, Low — 72 ч.
/// </summary>
public class SlaCalculator
{
    public DateTimeOffset CalculateSlaDeadline(DateTimeOffset createdAt, Priority priority)
    {
        return priority switch
        {
            Priority.Critical => createdAt.AddHours(4),
            Priority.High => createdAt.AddHours(8),
            Priority.Normal => createdAt.AddHours(24),
            Priority.Low => createdAt.AddHours(72),
            _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "Неизвестный приоритет заявки.")
        };
    }

    public bool IsOverdue(DateTimeOffset createdAt, Priority priority, DateTimeOffset now)
    {
        return CalculateSlaDeadline(createdAt, priority) < now;
    }
}
