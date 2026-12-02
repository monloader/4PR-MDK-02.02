namespace HelpDesk.Core.Domain;

public class StatusCount
{
    public Status Status { get; init; }

    public int Count { get; init; }
}

public class TicketStatistics
{
    public IReadOnlyList<StatusCount> CountByStatus { get; init; } = Array.Empty<StatusCount>();

    public int TotalCount { get; init; }

    /// <summary>Среднее время решения (от создания до перевода в Closed) в часах.</summary>
    public double? AverageResolutionHours { get; init; }

    public int OverdueCount { get; init; }
}
