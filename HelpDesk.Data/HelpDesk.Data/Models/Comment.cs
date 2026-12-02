using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Models;

public partial class Comment
{
    public int Id { get; set; }

    public int Ticket { get; set; }

    public int Author { get; set; }

    public string Comment1 { get; set; } = null!;

    public DateTime DateCreate { get; set; }

    public virtual Employee AuthorNavigation { get; set; } = null!;

    public virtual Ticket TicketNavigation { get; set; } = null!;
}
