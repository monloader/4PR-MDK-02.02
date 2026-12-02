namespace HelpDesk.Core.Domain;

/// <summary>Статус заявки. Значения совпадают с id в таблице ticket_statuses.</summary>
public enum Status
{
    New = 1,
    InProgress = 2,
    Resolved = 3,
    Closed = 4,
    Cancelled = 5
}
