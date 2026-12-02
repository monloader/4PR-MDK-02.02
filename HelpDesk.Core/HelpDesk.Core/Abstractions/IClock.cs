namespace HelpDesk.Core.Abstractions;

/// <summary>Источник текущего времени. Позволяет делать бизнес-логику детерминированной в тестах.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
