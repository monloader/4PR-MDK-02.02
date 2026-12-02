using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;

namespace HelpDesk.Tests.Unit.Fakes;

public class FakeEquipmentRepository : IEquipmentRepository
{
    public List<Equipment> Storage { get; } = new();

    public Task<Equipment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Storage.FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<Equipment>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Equipment> result = Storage
            .Where(e => includeDeleted || !e.IsDeleted)
            .ToList();

        return Task.FromResult(result);
    }
}
