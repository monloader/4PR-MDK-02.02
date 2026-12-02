using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public int Author { get; set; }

    public int? Equipment { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int Priority { get; set; }

    public int Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? Performer { get; set; }

    public virtual Employee AuthorNavigation { get; set; } = null!;

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Equipment? EquipmentNavigation { get; set; }

    public virtual Employee? PerformerNavigation { get; set; }

    public virtual TicketPriority PriorityNavigation { get; set; } = null!;

    public virtual TicketStatus StatusNavigation { get; set; } = null!;

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();
}
