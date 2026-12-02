using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;

namespace HelpDesk.Tests.Unit.Fakes;

/// <summary>Ручная заглушка репозитория заявок: данные лежат в памяти, БД не используется.</summary>
public class FakeTicketRepository : ITicketRepository
{
    public List<Ticket> Storage { get; } = new();

    public List<TicketStatusHistoryEntry> History { get; } = new();

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Storage.FirstOrDefault(t => t.Id == id));

    public Task<IReadOnlyList<Ticket>> GetAllAsync(TicketFilter? filter = null, CancellationToken cancellationToken = default)
    {
        IEnumerable<Ticket> query = Storage;

        if (filter?.Status is Status status)
        {
            query = query.Where(t => t.Status == status);
        }

        if (filter?.Priority is Priority priority)
        {
            query = query.Where(t => t.Priority == priority);
        }

        if (filter?.Performer is int performer)
        {
            query = query.Where(t => t.Performer == performer);
        }

        if (filter?.CreatedFrom is DateTimeOffset from)
        {
            query = query.Where(t => t.CreatedAt >= from);
        }

        if (filter?.CreatedTo is DateTimeOffset to)
        {
            query = query.Where(t => t.CreatedAt <= to);
        }

        IReadOnlyList<Ticket> result = query.OrderByDescending(t => t.CreatedAt).ToList();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<Ticket>> GetByPerformerAsync(
        int employeeId,
        bool onlyOpen,
        CancellationToken cancellationToken = default)
    {
        var query = Storage.Where(t => t.Performer == employeeId);
        if (onlyOpen)
        {
            query = query.Where(t => t.Status is not (Status.Closed or Status.Cancelled));
        }

        IReadOnlyList<Ticket> result = query.ToList();
        return Task.FromResult(result);
    }

    public Task<int> CreateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        ticket.Id = Storage.Count == 0 ? 1 : Storage.Max(t => t.Id) + 1;
        Storage.Add(ticket);
        return Task.FromResult(ticket.Id);
    }

    public Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        var index = Storage.FindIndex(t => t.Id == ticket.Id);
        if (index >= 0)
        {
            Storage[index] = ticket;
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TicketStatusHistoryEntry>> GetHistoryAsync(
        int ticketId,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TicketStatusHistoryEntry> result = History.Where(h => h.Ticket == ticketId).ToList();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<TicketStatusHistoryEntry>> GetAllHistoryAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TicketStatusHistoryEntry> result = History.ToList();
        return Task.FromResult(result);
    }

    public Task ChangeStatusAsync(
        int ticketId,
        Status expectedStatus,
        Status newStatus,
        int authorChange,
        DateTimeOffset changedAt,
        CancellationToken cancellationToken = default)
    {
        var ticket = Storage.First(t => t.Id == ticketId);
        if (ticket.Status != expectedStatus)
        {
            throw new DomainException("Статус заявки уже был изменён.");
        }

        ticket.Status = newStatus;
        History.Add(new TicketStatusHistoryEntry
        {
            Id = History.Count + 1,
            Ticket = ticketId,
            FirstStatus = expectedStatus,
            LastStatus = newStatus,
            DateChanged = changedAt,
            AuthorChange = authorChange
        });

        return Task.CompletedTask;
    }
}
