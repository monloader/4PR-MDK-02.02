using HelpDesk.Core.Services;
using HelpDesk.Data.Models;
using HelpDesk.Data.Repositories;

namespace HelpDesk;

/// <summary>Точка сборки слоёв: UI → Core → Data.</summary>
public static class AppServices
{
    private static DBContext CreateContext() => new();

    public static TicketService CreateTicketService()
    {
        return new TicketService(
            new EfTicketRepository(CreateContext),
            new EfEmployeeRepository(CreateContext),
            new EfEquipmentRepository(CreateContext));
    }
}
