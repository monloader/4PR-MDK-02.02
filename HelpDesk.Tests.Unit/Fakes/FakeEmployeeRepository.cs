using HelpDesk.Core.Abstractions;
using HelpDesk.Core.Domain;

namespace HelpDesk.Tests.Unit.Fakes;

public class FakeEmployeeRepository : IEmployeeRepository
{
    public List<Employee> Storage { get; } = new();

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(Storage.FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<Employee>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Employee> result = Storage
            .Where(e => includeDeleted || !e.IsDeleted)
            .OrderBy(e => e.Fio)
            .ToList();

        return Task.FromResult(result);
    }

    public Task SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = Storage.FirstOrDefault(e => e.Id == id)
            ?? throw new NotFoundException($"Сотрудник с Id={id} не найден.");

        employee.IsDeleted = true;
        return Task.CompletedTask;
    }
}
