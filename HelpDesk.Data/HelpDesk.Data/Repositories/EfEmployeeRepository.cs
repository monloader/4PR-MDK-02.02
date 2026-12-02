using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;
using HelpDesk.Data.Models;
using Microsoft.EntityFrameworkCore;
using CoreEmployee = HelpDesk.Core.Domain.Employee;
using EmployeeEntity = HelpDesk.Data.Models.Employee;

namespace HelpDesk.Data.Repositories;

public sealed class EfEmployeeRepository : IEmployeeRepository
{
    private readonly Func<DBContext> _contextFactory;

    public EfEmployeeRepository(Func<DBContext> contextFactory)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }

    public async Task<CoreEmployee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();
        var entity = await db.Employees
            .AsNoTracking()
            .Include(e => e.RoleNavigation)
            .Include(e => e.DepartmentNavigation)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        return entity is null ? null : Map(entity);
    }

    public async Task<IReadOnlyList<CoreEmployee>> GetAllAsync(
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var query = db.Employees
            .AsNoTracking()
            .Include(e => e.RoleNavigation)
            .Include(e => e.DepartmentNavigation)
            .AsQueryable();

        if (!includeDeleted)
        {
            query = query.Where(e => !e.IsDeleted);
        }

        var entities = await query
            .OrderBy(e => e.Fio)
            .ToListAsync(cancellationToken);

        return entities.Select(Map).ToList();
    }

    public async Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = _contextFactory();

        var entity = await db.Employees.FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Сотрудник с Id={id} не найден.");

        entity.IsDeleted = true;
        await db.SaveChangesAsync(cancellationToken);
    }

    private static CoreEmployee Map(EmployeeEntity entity)
    {
        return new CoreEmployee
        {
            Id = entity.Id,
            Fio = entity.Fio,
            Role = entity.Role,
            Department = entity.Department,
            IsDeleted = entity.IsDeleted,
            RoleName = entity.RoleNavigation?.Name,
            DepartmentName = entity.DepartmentNavigation?.Name
        };
    }
}
