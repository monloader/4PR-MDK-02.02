using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using CoreTicket = HelpDesk.Core.Domain.Ticket;
using TicketEntity = HelpDesk.Data.Models.Ticket;

namespace HelpDesk.Data.Repositories;

public sealed class EfTicketRepository : ITicketRepository
{
    private readonly Func<DBContext> _contextFactory;

    public EfTicketRepository(Func<DBContext> contextFactory)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }

    public async Task<CoreTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();
        var entity = await db.Tickets
            .AsNoTracking()
            .Include(t => t.AuthorNavigation)
            .Include(t => t.PerformerNavigation)
            .Include(t => t.EquipmentNavigation)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        return entity is null ? null : Map(entity);
    }

    public async Task<IReadOnlyList<CoreTicket>> GetAllAsync(
        TicketFilter? filter = null,
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var query = db.Tickets
            .AsNoTracking()
            .Include(t => t.AuthorNavigation)
            .Include(t => t.PerformerNavigation)
            .Include(t => t.EquipmentNavigation)
            .AsQueryable();

        if (filter?.Status is Status status)
        {
            query = query.Where(t => t.Status == (int)status);
        }

        if (filter?.Priority is Priority priority)
        {
            query = query.Where(t => t.Priority == (int)priority);
        }

        if (filter?.Performer is int performer)
        {
            query = query.Where(t => t.Performer == performer);
        }

        if (filter?.CreatedFrom is DateTimeOffset from)
        {
            var fromUtc = Mapping.ToUtc(from);
            query = query.Where(t => t.CreatedAt >= fromUtc);
        }

        if (filter?.CreatedTo is DateTimeOffset to)
        {
            var toUtc = Mapping.ToUtc(to);
            query = query.Where(t => t.CreatedAt <= toUtc);
        }

        var entities = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return entities.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<CoreTicket>> GetByPerformerAsync(
        int employeeId,
        bool onlyOpen,
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var query = db.Tickets
            .AsNoTracking()
            .Include(t => t.AuthorNavigation)
            .Include(t => t.PerformerNavigation)
            .Include(t => t.EquipmentNavigation)
            .Where(t => t.Performer == employeeId);

        if (onlyOpen)
        {
            query = query.Where(t => t.Status != (int)Status.Closed && t.Status != (int)Status.Cancelled);
        }

        var entities = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return entities.Select(Map).ToList();
    }

    public async Task<int> CreateAsync(CoreTicket ticket, CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var entity = new TicketEntity
        {
            Author = ticket.Author,
            Equipment = ticket.Equipment,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = (int)ticket.Priority,
            Status = (int)Status.New,
            CreatedAt = Mapping.ToUtc(ticket.CreatedAt),
            Performer = ticket.Performer
        };

        db.Tickets.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync(CoreTicket ticket, CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var entity = await db.Tickets.FirstOrDefaultAsync(t => t.Id == ticket.Id, cancellationToken)
            ?? throw new NotFoundException($"Заявка с Id={ticket.Id} не найдена.");

        entity.Title = ticket.Title;
        entity.Description = ticket.Description;
        entity.Priority = (int)ticket.Priority;
        entity.Equipment = ticket.Equipment;
        entity.Performer = ticket.Performer;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TicketStatusHistoryEntry>> GetHistoryAsync(
        int ticketId,
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var entities = await db.TicketStatusHistories
            .AsNoTracking()
            .Include(h => h.AuthorChangeNavigation)
            .Where(h => h.Ticket == ticketId)
            .OrderBy(h => h.DateChanged)
            .ToListAsync(cancellationToken);

        return entities.Select(MapHistory).ToList();
    }

    public async Task<IReadOnlyList<TicketStatusHistoryEntry>> GetAllHistoryAsync(
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var entities = await db.TicketStatusHistories
            .AsNoTracking()
            .OrderBy(h => h.DateChanged)
            .ToListAsync(cancellationToken);

        return entities.Select(MapHistory).ToList();
    }

    public async Task ChangeStatusAsync(
        int ticketId,
        Status expectedStatus,
        Status newStatus,
        int authorChange,
        DateTimeOffset changedAt,
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var entity = await db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken)
            ?? throw new NotFoundException($"Заявка с Id={ticketId} не найдена.");

        if (entity.Status != (int)expectedStatus)
        {
            throw new DomainException(
                "Статус заявки уже был изменён другим пользователем. Обновите список и повторите операцию.");
        }

        entity.Status = (int)newStatus;

        db.TicketStatusHistories.Add(new TicketStatusHistory
        {
            Ticket = ticketId,
            FirstStatus = (int)expectedStatus,
            LastStatus = (int)newStatus,
            DateChanged = Mapping.ToUtc(changedAt),
            AuthorChange = authorChange
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static CoreTicket Map(TicketEntity entity)
    {
        return new CoreTicket
        {
            Id = entity.Id,
            Author = entity.Author,
            Equipment = entity.Equipment,
            Title = entity.Title,
            Description = entity.Description,
            Priority = Mapping.ToPriority(entity.Priority),
            Status = Mapping.ToStatus(entity.Status),
            CreatedAt = Mapping.ToOffset(entity.CreatedAt),
            Performer = entity.Performer,
            AuthorName = entity.AuthorNavigation?.Fio,
            PerformerName = entity.PerformerNavigation?.Fio,
            EquipmentName = entity.EquipmentNavigation?.Name
        };
    }

    private static TicketStatusHistoryEntry MapHistory(TicketStatusHistory entity)
    {
        return new TicketStatusHistoryEntry
        {
            Id = entity.Id,
            Ticket = entity.Ticket,
            FirstStatus = Mapping.ToStatus(entity.FirstStatus),
            LastStatus = Mapping.ToStatus(entity.LastStatus),
            DateChanged = Mapping.ToOffset(entity.DateChanged),
            AuthorChange = entity.AuthorChange,
            AuthorName = entity.AuthorChangeNavigation?.Fio
        };
    }
}
