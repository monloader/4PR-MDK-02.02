using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Models;

public partial class TicketStatusHistory
{
    public int Id { get; set; }

    public int Ticket { get; set; }

    public int FirstStatus { get; set; }

    public int LastStatus { get; set; }

    public DateTime DateChanged { get; set; }

    public int AuthorChange { get; set; }

    public virtual Employee AuthorChangeNavigation { get; set; } = null!;

    public virtual TicketStatus FirstStatusNavigation { get; set; } = null!;

    public virtual TicketStatus LastStatusNavigation { get; set; } = null!;

    public virtual Ticket TicketNavigation { get; set; } = null!;
}
