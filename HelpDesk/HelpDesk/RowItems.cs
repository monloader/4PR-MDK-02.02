using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;

namespace HelpDesk;

public sealed class FilterOption<T>
{
    public FilterOption(string name, T value)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; }

    public T Value { get; }
}

public sealed class TicketRow
{
    private static readonly SlaCalculator SlaCalculator = new();

    public TicketRow(Ticket ticket)
    {
        Ticket = ticket;
    }

    public Ticket Ticket { get; }

    public int Id => Ticket.Id;

    public string Title => Ticket.Title;

    public string AuthorName => Ticket.AuthorName ?? $"#{Ticket.Author}";

    public string EquipmentName => Ticket.EquipmentName ?? "—";

    public Priority Priority => Ticket.Priority;

    public Status Status => Ticket.Status;

    public DateTimeOffset CreatedAtLocal => Ticket.CreatedAt.ToLocalTime();

    public string PerformerName => Ticket.PerformerName ?? "—";

    public DateTimeOffset SlaDeadlineLocal =>
        SlaCalculator.CalculateSlaDeadline(Ticket.CreatedAt, Ticket.Priority).ToLocalTime();

    public bool IsOverdue =>
        Ticket.Status is not (Status.Closed or Status.Cancelled) &&
        SlaCalculator.IsOverdue(Ticket.CreatedAt, Ticket.Priority, DateTimeOffset.UtcNow);

    public string OverdueText => IsOverdue ? "Да" : "Нет";
}

public sealed class EmployeeRow
{
    public EmployeeRow(Employee employee)
    {
        Employee = employee;
    }

    public Employee Employee { get; }

    public int Id => Employee.Id;

    public string Fio => Employee.Fio;

    public string? RoleName => Employee.RoleName;

    public string? DepartmentName => Employee.DepartmentName;

    public string IsDeletedText => Employee.IsDeleted ? "Да" : "Нет";
}

public sealed class EquipmentRow
{
    public EquipmentRow(Equipment equipment)
    {
        Equipment = equipment;
    }

    public Equipment Equipment { get; }

    public int Id => Equipment.Id;

    public string InventoryNumber => Equipment.InventoryNumber;

    public string Name => Equipment.Name;

    public string? DepartmentName => Equipment.DepartmentName;

    public string IsDeletedText => Equipment.IsDeleted ? "Да" : "Нет";
}
