using HelpDesk.Core.Domain;

namespace HelpDesk.Core.Abstractions;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Employee>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default);

    /// <summary>Мягкое удаление: is_deleted = true, физического удаления нет.</summary>
    Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
}
