using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using CoreEquipment = HelpDesk.Core.Domain.Equipment;
using EquipmentEntity = HelpDesk.Data.Models.Equipment;

namespace HelpDesk.Data.Repositories;

public sealed class EfEquipmentRepository : IEquipmentRepository
{
    private readonly Func<DBContext> _contextFactory;

    public EfEquipmentRepository(Func<DBContext> contextFactory)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }

    public async Task<CoreEquipment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();
        var entity = await db.Equipment
            .AsNoTracking()
            .Include(e => e.DepartmentNavigation)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        return entity is null ? null : Map(entity);
    }

    public async Task<IReadOnlyList<CoreEquipment>> GetAllAsync(
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var query = db.Equipment
            .AsNoTracking()
            .Include(e => e.DepartmentNavigation)
            .AsQueryable();

        if (!includeDeleted)
        {
            query = query.Where(e => !e.IsDeleted);
        }

        var entities = await query
            .OrderBy(e => e.InventoryNumber)
            .ToListAsync(cancellationToken);

        return entities.Select(Map).ToList();
    }

    private static CoreEquipment Map(EquipmentEntity entity)
    {
        return new CoreEquipment
        {
            Id = entity.Id,
            InventoryNumber = entity.InventoryNumber,
            Name = entity.Name,
            Department = entity.Department,
            IsDeleted = entity.IsDeleted,
            DepartmentName = entity.DepartmentNavigation?.Name
        };
    }
}
