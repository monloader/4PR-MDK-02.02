using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Fio { get; set; } = null!;

    public int? Role { get; set; }

    public int? Department { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Department? DepartmentNavigation { get; set; }

    public virtual Role? RoleNavigation { get; set; }

    public virtual ICollection<Ticket> TicketAuthorNavigations { get; set; } = new List<Ticket>();

    public virtual ICollection<Ticket> TicketPerformerNavigations { get; set; } = new List<Ticket>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();
}
