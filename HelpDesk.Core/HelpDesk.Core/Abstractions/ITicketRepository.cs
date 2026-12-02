using HelpDesk.Core.Domain;

namespace HelpDesk.Core.Abstractions;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Ticket>> GetAllAsync(TicketFilter? filter = null, CancellationToken cancellationToken = default);

    /// <summary>Заявки, назначенные сотруднику. onlyOpen — только незакрытые (не Closed/Cancelled).</summary>
    Task<IReadOnlyList<Ticket>> GetByPerformerAsync(int employeeId, bool onlyOpen, CancellationToken cancellationToken = default);

    Task<int> CreateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    /// <summary>Обновляет поля заявки, не меняя статус (статус меняется только через ChangeStatusAsync).</summary>
    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketStatusHistoryEntry>> GetHistoryAsync(int ticketId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketStatusHistoryEntry>> GetAllHistoryAsync(CancellationToken cancellationToken = default);

    /// <summary>Атомарно меняет статус и пишет запись в ticket_status_history.</summary>
    Task ChangeStatusAsync(
        int ticketId,
        Status expectedStatus,
        Status newStatus,
        int authorChange,
        DateTimeOffset changedAt,
        CancellationToken cancellationToken = default);
}
