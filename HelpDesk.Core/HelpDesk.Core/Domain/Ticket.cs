namespace HelpDesk.Core.Domain;

public class Ticket
{
    public int Id { get; set; }

    public int Author { get; set; }

    public int? Equipment { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Priority Priority { get; set; }

    public Status Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public int? Performer { get; set; }

    // Заполняются репозиторием для отображения в UI.
    public string? AuthorName { get; set; }

    public string? PerformerName { get; set; }

    public string? EquipmentName { get; set; }
}
