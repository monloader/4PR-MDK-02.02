namespace HelpDesk.Core.Domain;

public class TicketFilter
{
    public Status? Status { get; set; }

    public Priority? Priority { get; set; }

    public int? Performer { get; set; }

    public DateTimeOffset? CreatedFrom { get; set; }

    public DateTimeOffset? CreatedTo { get; set; }
}
