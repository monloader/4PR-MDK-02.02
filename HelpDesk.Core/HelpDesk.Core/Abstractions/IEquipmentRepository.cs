using HelpDesk.Core.Domain;

namespace HelpDesk.Core.Abstractions;

public interface IEquipmentRepository
{
    Task<Equipment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Equipment>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default);
}
