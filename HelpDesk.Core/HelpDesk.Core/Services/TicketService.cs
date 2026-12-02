using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;

namespace HelpDesk.Core.Services;

/// <summary>Бизнес-логика работы с заявками.</summary>
public class TicketService
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;

    private readonly ITicketRepository _tickets;
    private readonly IEmployeeRepository _employees;
    private readonly IEquipmentRepository _equipment;
    private readonly SlaCalculator _slaCalculator;
    private readonly StatusTransitionValidator _transitions;
    private readonly IClock _clock;

    public TicketService(
        ITicketRepository tickets,
        IEmployeeRepository employees,
        IEquipmentRepository equipment,
        SlaCalculator? slaCalculator = null,
        StatusTransitionValidator? transitions = null,
        IClock? clock = null)
    {
        _tickets = tickets ?? throw new ArgumentNullException(nameof(tickets));
        _employees = employees ?? throw new ArgumentNullException(nameof(employees));
        _equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        _slaCalculator = slaCalculator ?? new SlaCalculator();
        _transitions = transitions ?? new StatusTransitionValidator();
        _clock = clock ?? SystemClock.Instance;
    }

    public Task<IReadOnlyList<Ticket>> GetTicketsAsync(TicketFilter? filter = null, CancellationToken cancellationToken = default)
        => _tickets.GetAllAsync(filter, cancellationToken);

    public Task<IReadOnlyList<Employee>> GetEmployeesAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
        => _employees.GetAllAsync(includeDeleted, cancellationToken);

    public Task<IReadOnlyList<Equipment>> GetEquipmentAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
        => _equipment.GetAllAsync(includeDeleted, cancellationToken);

    public Task<IReadOnlyList<TicketStatusHistoryEntry>> GetHistoryAsync(int ticketId, CancellationToken cancellationToken = default)
        => _tickets.GetHistoryAsync(ticketId, cancellationToken);

    public async Task<int> CreateTicketAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        ValidateTitle(ticket.Title);
        ValidateDescription(ticket.Description);
        ValidatePriority(ticket.Priority);

        var author = await _employees.GetByIdAsync(ticket.Author, cancellationToken)
            ?? throw new NotFoundException($"Сотрудник с Id={ticket.Author} не найден.");
        if (author.IsDeleted)
        {
            throw new DomainException("Нельзя создать заявку от удалённого сотрудника.");
        }

        if (ticket.Equipment is int equipmentId)
        {
            var equipment = await _equipment.GetByIdAsync(equipmentId, cancellationToken)
                ?? throw new NotFoundException($"Оборудование с Id={equipmentId} не найдено.");
            if (equipment.IsDeleted)
            {
                throw new DomainException("Нельзя указать удалённое оборудование.");
            }
        }

        if (ticket.Performer is int performerId)
        {
            await EnsureEmployeeCanBePerformerAsync(performerId, cancellationToken);
        }

        ticket.Title = ticket.Title.Trim();
        ticket.Status = Status.New;
        if (ticket.CreatedAt == default)
        {
            ticket.CreatedAt = _clock.UtcNow;
        }

        return await _tickets.CreateAsync(ticket, cancellationToken);
    }

    public async Task UpdateTicketAsync(
        int ticketId,
        string title,
        string? description,
        Priority priority,
        int? equipmentId,
        CancellationToken cancellationToken = default)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        ValidatePriority(priority);

        var ticket = await GetRequiredTicketAsync(ticketId, cancellationToken);
        if (ticket.Status is Status.Closed or Status.Cancelled)
        {
            throw new DomainException("Нельзя редактировать закрытую или отменённую заявку.");
        }

        if (equipmentId is int id)
        {
            var equipment = await _equipment.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Оборудование с Id={id} не найдено.");
            if (equipment.IsDeleted)
            {
                throw new DomainException("Нельзя указать удалённое оборудование.");
            }
        }

        ticket.Title = title.Trim();
        ticket.Description = description;
        ticket.Priority = priority;
        ticket.Equipment = equipmentId;
        await _tickets.UpdateAsync(ticket, cancellationToken);
    }

    public async Task AssignExecutorAsync(int ticketId, int employeeId, CancellationToken cancellationToken = default)
    {
        var ticket = await GetRequiredTicketAsync(ticketId, cancellationToken);
        if (ticket.Status is Status.Closed or Status.Cancelled)
        {
            throw new DomainException("Нельзя назначить исполнителя на закрытую или отменённую заявку.");
        }

        await EnsureEmployeeCanBePerformerAsync(employeeId, cancellationToken);

        ticket.Performer = employeeId;
        await _tickets.UpdateAsync(ticket, cancellationToken);
    }

    public async Task ChangeStatusAsync(
        int ticketId,
        Status newStatus,
        int authorChange,
        CancellationToken cancellationToken = default)
    {
        var ticket = await GetRequiredTicketAsync(ticketId, cancellationToken);

        if (!_transitions.IsTransitionAllowed(ticket.Status, newStatus))
        {
            throw new DomainException($"Недопустимый переход статуса: {ticket.Status} → {newStatus}.");
        }

        var author = await _employees.GetByIdAsync(authorChange, cancellationToken)
            ?? throw new NotFoundException($"Сотрудник с Id={authorChange} не найден.");

        await _tickets.ChangeStatusAsync(
            ticketId,
            ticket.Status,
            newStatus,
            author.Id,
            _clock.UtcNow,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> GetOverdueTicketsAsync(CancellationToken cancellationToken = default)
    {
        var tickets = await _tickets.GetAllAsync(cancellationToken: cancellationToken);
        var now = _clock.UtcNow;

        return tickets
            .Where(t => t.Status is not (Status.Closed or Status.Cancelled))
            .Where(t => _slaCalculator.IsOverdue(t.CreatedAt, t.Priority, now))
            .OrderBy(t => t.CreatedAt)
            .ToList();
    }

    public async Task<TicketStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var tickets = await _tickets.GetAllAsync(cancellationToken: cancellationToken);
        var history = await _tickets.GetAllHistoryAsync(cancellationToken);
        var now = _clock.UtcNow;

        var countByStatus = Enum.GetValues<Status>()
            .Select(s => new StatusCount { Status = s, Count = tickets.Count(t => t.Status == s) })
            .ToList();

        var resolutionHours = new List<double>();
        foreach (var ticket in tickets)
        {
            var closeEntry = history
                .Where(h => h.Ticket == ticket.Id && h.LastStatus == Status.Closed)
                .OrderBy(h => h.DateChanged)
                .FirstOrDefault();
            if (closeEntry is not null)
            {
                resolutionHours.Add((closeEntry.DateChanged - ticket.CreatedAt).TotalHours);
            }
        }

        var overdueCount = tickets.Count(t =>
            t.Status is not (Status.Closed or Status.Cancelled) &&
            _slaCalculator.IsOverdue(t.CreatedAt, t.Priority, now));

        return new TicketStatistics
        {
            CountByStatus = countByStatus,
            TotalCount = tickets.Count,
            AverageResolutionHours = resolutionHours.Count > 0 ? resolutionHours.Average() : null,
            OverdueCount = overdueCount
        };
    }

    public async Task SoftDeleteEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken)
            ?? throw new NotFoundException($"Сотрудник с Id={employeeId} не найден.");

        if (employee.IsDeleted)
        {
            return;
        }

        var openTickets = await _tickets.GetByPerformerAsync(employeeId, onlyOpen: true, cancellationToken);
        if (openTickets.Count > 0)
        {
            throw new DomainException(
                $"Нельзя удалить сотрудника «{employee.Fio}»: на нём {openTickets.Count} незакрытых заявок.");
        }

        await _employees.SoftDeleteAsync(employeeId, cancellationToken);
    }

    private async Task<Ticket> GetRequiredTicketAsync(int ticketId, CancellationToken cancellationToken)
    {
        return await _tickets.GetByIdAsync(ticketId, cancellationToken)
            ?? throw new NotFoundException($"Заявка с Id={ticketId} не найдена.");
    }

    private async Task EnsureEmployeeCanBePerformerAsync(int employeeId, CancellationToken cancellationToken)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken)
            ?? throw new NotFoundException($"Сотрудник с Id={employeeId} не найден.");
        if (employee.IsDeleted)
        {
            throw new DomainException("Нельзя назначить исполнителем удалённого сотрудника.");
        }
    }

    private static void ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Заголовок заявки (Title) не может быть пустым.");
        }

        if (title.Trim().Length > MaxTitleLength)
        {
            throw new DomainException($"Заголовок заявки (Title) не может быть длиннее {MaxTitleLength} символов.");
        }
    }

    private static void ValidateDescription(string? description)
    {
        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new DomainException($"Описание заявки (Description) не может быть длиннее {MaxDescriptionLength} символов.");
        }
    }

    private static void ValidatePriority(Priority priority)
    {
        if (!Enum.IsDefined(priority))
        {
            throw new DomainException("Неизвестный приоритет заявки (Priority).");
        }
    }
}
