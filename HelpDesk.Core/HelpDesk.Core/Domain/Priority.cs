namespace HelpDesk.Core.Domain;

/// <summary>Приоритет заявки. Значения совпадают с id в таблице ticket_priorities.</summary>
public enum Priority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}
