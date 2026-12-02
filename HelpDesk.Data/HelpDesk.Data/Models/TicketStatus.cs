using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Models;

public partial class TicketStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<TicketStatusHistory> TicketStatusHistoryFirstStatusNavigations { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistoryLastStatusNavigations { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
