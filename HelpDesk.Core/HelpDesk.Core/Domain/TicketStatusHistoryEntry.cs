namespace HelpDesk.Core.Domain;

public class TicketStatusHistoryEntry
{
    public int Id { get; set; }

    public int Ticket { get; set; }

    public Status FirstStatus { get; set; }

    public Status LastStatus { get; set; }

    public DateTimeOffset DateChanged { get; set; }

    public int AuthorChange { get; set; }

    public string? AuthorName { get; set; }
}
