using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;
using HelpDesk.Tests.Unit.Fakes;

namespace HelpDesk.Tests.Unit;

public class TicketServiceTests
{
    private sealed record TestContext(
        TicketService Service,
        FakeTicketRepository Tickets,
        FakeEmployeeRepository Employees,
        FakeEquipmentRepository Equipment,
        FakeClock Clock);

    private static TestContext CreateContext()
    {
        var tickets = new FakeTicketRepository();
        var employees = new FakeEmployeeRepository();
        employees.Storage.Add(new Employee { Id = 1, Fio = "Иванов Иван" });
        employees.Storage.Add(new Employee { Id = 2, Fio = "Петров Пётр" });

        var equipment = new FakeEquipmentRepository();
        equipment.Storage.Add(new Equipment { Id = 1, InventoryNumber = "INV-001", Name = "Ноутбук Dell" });

        var clock = new FakeClock();
        var service = new TicketService(tickets, employees, equipment, new SlaCalculator(), new StatusTransitionValidator(), clock);

        return new TestContext(service, tickets, employees, equipment, clock);
    }

    [Fact]
    public async Task CreateTicket_ValidData_ReturnsIdAndSetsNewStatus()
    {
        // Arrange
        var ctx = CreateContext();
        var ticket = new Ticket
        {
            Author = 1,
            Equipment = 1,
            Title = "Не включается ноутбук",
            Description = "Нет реакции на кнопку питания",
            Priority = Priority.High
        };

        // Act
        var id = await ctx.Service.CreateTicketAsync(ticket);

        // Assert
        Assert.True(id > 0);
        Assert.Equal(Status.New, ctx.Tickets.Storage.Single().Status);
        Assert.Equal(ctx.Clock.UtcNow, ctx.Tickets.Storage.Single().CreatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateTicket_EmptyTitle_ThrowsDomainException(string title)
    {
        // Arrange
        var ctx = CreateContext();
        var ticket = new Ticket { Author = 1, Title = title, Priority = Priority.Normal };

        // Act
        var ex = await Assert.ThrowsAsync<DomainException>(() => ctx.Service.CreateTicketAsync(ticket));

        // Assert
        Assert.Contains("Title", ex.Message);
    }

    [Fact]
    public async Task CreateTicket_DescriptionLongerThan2000_ThrowsDomainException()
    {
        // Arrange
        var ctx = CreateContext();
        var ticket = new Ticket
        {
            Author = 1,
            Title = "Заявка",
            Description = new string('D', 2001),
            Priority = Priority.Low
        };

        // Act
        var ex = await Assert.ThrowsAsync<DomainException>(() => ctx.Service.CreateTicketAsync(ticket));

        // Assert
        Assert.Contains("Description", ex.Message);
    }

    [Fact]
    public async Task CreateTicket_UnknownPriority_ThrowsDomainException()
    {
        // Arrange
        var ctx = CreateContext();
        var ticket = new Ticket { Author = 1, Title = "Заявка", Priority = (Priority)999 };

        // Act
        var ex = await Assert.ThrowsAsync<DomainException>(() => ctx.Service.CreateTicketAsync(ticket));

        // Assert
        Assert.Contains("Priority", ex.Message);
    }

    [Fact]
    public async Task ChangeStatus_ClosedToNew_ThrowsDomainException()
    {
        // Arrange
        var ctx = CreateContext();
        ctx.Tickets.Storage.Add(new Ticket { Id = 1, Author = 1, Title = "Заявка", Status = Status.Closed });

        // Act
        var ex = await Assert.ThrowsAsync<DomainException>(
            () => ctx.Service.ChangeStatusAsync(1, Status.New, authorChange: 1));

        // Assert
        Assert.Contains("Недопустимый переход", ex.Message);
    }

    [Fact]
    public async Task ChangeStatus_NewToInProgress_UpdatesStatusAndWritesHistory()
    {
        // Arrange
        var ctx = CreateContext();
        ctx.Tickets.Storage.Add(new Ticket { Id = 1, Author = 1, Title = "Заявка", Status = Status.New });

        // Act
        await ctx.Service.ChangeStatusAsync(1, Status.InProgress, authorChange: 1);

        // Assert
        Assert.Equal(Status.InProgress, ctx.Tickets.Storage[0].Status);
        var entry = Assert.Single(ctx.Tickets.History);
        Assert.Equal(Status.New, entry.FirstStatus);
        Assert.Equal(Status.InProgress, entry.LastStatus);
        Assert.Equal(ctx.Clock.UtcNow, entry.DateChanged);
    }

    [Fact]
    public async Task AssignExecutor_DeletedEmployee_ThrowsDomainException()
    {
        // Arrange
        var ctx = CreateContext();
        ctx.Employees.Storage[1].IsDeleted = true;
        ctx.Tickets.Storage.Add(new Ticket { Id = 1, Author = 1, Title = "Заявка", Status = Status.New });

        // Act
        var ex = await Assert.ThrowsAsync<DomainException>(() => ctx.Service.AssignExecutorAsync(1, 2));

        // Assert
        Assert.Contains("удалённого", ex.Message);
    }

    [Fact]
    public async Task SoftDeleteEmployee_WithOpenTickets_ThrowsDomainException()
    {
        // Arrange
        var ctx = CreateContext();
        ctx.Tickets.Storage.Add(new Ticket
        {
            Id = 1,
            Author = 1,
            Performer = 1,
            Title = "Заявка",
            Status = Status.InProgress
        });

        // Act
        var ex = await Assert.ThrowsAsync<DomainException>(() => ctx.Service.SoftDeleteEmployeeAsync(1));

        // Assert
        Assert.Contains("незакрытых", ex.Message);
        Assert.False(ctx.Employees.Storage[0].IsDeleted);
    }

    [Fact]
    public async Task GetOverdueTickets_ReturnsOnlyNonTerminalOverdueTickets()
    {
        // Arrange
        var ctx = CreateContext();
        var now = ctx.Clock.UtcNow;
        ctx.Tickets.Storage.AddRange(new[]
        {
            new Ticket { Id = 1, Author = 1, Title = "Просрочена", Priority = Priority.Critical, Status = Status.New, CreatedAt = now.AddHours(-5) },
            new Ticket { Id = 2, Author = 1, Title = "В срок", Priority = Priority.Critical, Status = Status.New, CreatedAt = now.AddHours(-1) },
            new Ticket { Id = 3, Author = 1, Title = "Закрыта", Priority = Priority.Critical, Status = Status.Closed, CreatedAt = now.AddDays(-2) }
        });

        // Act
        var overdue = await ctx.Service.GetOverdueTicketsAsync();

        // Assert
        Assert.Equal(1, Assert.Single(overdue).Id);
    }

    [Fact]
    public async Task GetStatistics_ReturnsCountsAverageResolutionAndOverdue()
    {
        // Arrange
        var ctx = CreateContext();
        var now = ctx.Clock.UtcNow;
        ctx.Tickets.Storage.AddRange(new[]
        {
            new Ticket { Id = 1, Author = 1, Title = "Новая", Status = Status.New, Priority = Priority.Low, CreatedAt = now.AddHours(-1) },
            new Ticket { Id = 2, Author = 1, Title = "Закрыта 1", Status = Status.Closed, Priority = Priority.Normal, CreatedAt = now.AddHours(-10) },
            new Ticket { Id = 3, Author = 1, Title = "Закрыта 2", Status = Status.Closed, Priority = Priority.Normal, CreatedAt = now.AddHours(-5) }
        });
        ctx.Tickets.History.Add(new TicketStatusHistoryEntry
        {
            Id = 1, Ticket = 2, FirstStatus = Status.Resolved, LastStatus = Status.Closed, DateChanged = now.AddHours(-6), AuthorChange = 1
        });
        ctx.Tickets.History.Add(new TicketStatusHistoryEntry
        {
            Id = 2, Ticket = 3, FirstStatus = Status.Resolved, LastStatus = Status.Closed, DateChanged = now.AddHours(-4), AuthorChange = 1
        });

        // Act
        var statistics = await ctx.Service.GetStatisticsAsync();

        // Assert
        Assert.Equal(3, statistics.TotalCount);
        Assert.Equal(1, statistics.CountByStatus.Single(c => c.Status == Status.New).Count);
        Assert.Equal(2, statistics.CountByStatus.Single(c => c.Status == Status.Closed).Count);
        Assert.Equal(2.5, statistics.AverageResolutionHours!.Value, precision: 3);
        Assert.Equal(0, statistics.OverdueCount);
    }
}
