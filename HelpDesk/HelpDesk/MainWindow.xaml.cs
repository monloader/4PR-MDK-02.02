using System.Windows;
using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;
using HelpDesk.Views;

namespace HelpDesk;

public partial class MainWindow : Window
{
    private readonly TicketService _service = AppServices.CreateTicketService();
    private readonly StatusTransitionValidator _transitions = new();

    private IReadOnlyList<Employee> _employees = Array.Empty<Employee>();
    private IReadOnlyList<Equipment> _equipment = Array.Empty<Equipment>();

    public MainWindow()
    {
        InitializeComponent();
        UpdateActionState();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        InitFilterOptions();
        await ReloadAllAsync();
    }

    private void InitFilterOptions()
    {
        StatusFilter.ItemsSource = new List<FilterOption<Status?>>
        {
            new("Все", null),
            new("New", Status.New),
            new("InProgress", Status.InProgress),
            new("Resolved", Status.Resolved),
            new("Closed", Status.Closed),
            new("Cancelled", Status.Cancelled)
        };
        StatusFilter.SelectedIndex = 0;

        PriorityFilter.ItemsSource = new List<FilterOption<Priority?>>
        {
            new("Все", null),
            new("Low", Priority.Low),
            new("Normal", Priority.Normal),
            new("High", Priority.High),
            new("Critical", Priority.Critical)
        };
        PriorityFilter.SelectedIndex = 0;
    }

    private async Task ReloadAllAsync()
    {
        await EnsureReferenceDataAsync();
        await RefreshTicketsAsync();
        await RefreshDirectoriesAsync();
    }

    private async Task EnsureReferenceDataAsync()
    {
        _employees = await _service.GetEmployeesAsync();
        _equipment = await _service.GetEquipmentAsync();

        var performerItems = new List<FilterOption<int?>> { new("Все", null) };
        performerItems.AddRange(_employees.Select(e => new FilterOption<int?>(e.Fio, e.Id)));

        var previous = (PerformerFilter.SelectedItem as FilterOption<int?>)?.Value;
        PerformerFilter.ItemsSource = performerItems;
        PerformerFilter.SelectedIndex = performerItems.FindIndex(o => o.Value == previous);
        if (PerformerFilter.SelectedIndex < 0)
        {
            PerformerFilter.SelectedIndex = 0;
        }
    }

    private TicketFilter BuildFilter()
    {
        var filter = new TicketFilter
        {
            Status = (StatusFilter.SelectedItem as FilterOption<Status?>)?.Value,
            Priority = (PriorityFilter.SelectedItem as FilterOption<Priority?>)?.Value,
            Performer = (PerformerFilter.SelectedItem as FilterOption<int?>)?.Value
        };

        if (CreatedFromFilter.SelectedDate is DateTime from)
        {
            filter.CreatedFrom = new DateTimeOffset(DateTime.SpecifyKind(from.Date, DateTimeKind.Local));
        }

        if (CreatedToFilter.SelectedDate is DateTime to)
        {
            filter.CreatedTo = new DateTimeOffset(DateTime.SpecifyKind(to.Date.AddDays(1).AddTicks(-1), DateTimeKind.Local));
        }

        return filter;
    }

    private async Task RefreshTicketsAsync()
    {
        try
        {
            var tickets = await _service.GetTicketsAsync(BuildFilter());
            TicketsGrid.ItemsSource = tickets.Select(t => new TicketRow(t)).ToList();
            StatusText.Text = $"Загружено заявок: {tickets.Count}";
            UpdateActionState();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task RefreshDirectoriesAsync()
    {
        try
        {
            var employees = await _service.GetEmployeesAsync(includeDeleted: true);
            var equipment = await _service.GetEquipmentAsync(includeDeleted: true);
            EmployeesGrid.ItemsSource = employees.Select(e => new EmployeeRow(e)).ToList();
            EquipmentGrid.ItemsSource = equipment.Select(e => new EquipmentRow(e)).ToList();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async void ApplyFilter_Click(object sender, RoutedEventArgs e)
    {
        await EnsureReferenceDataAsync();
        await RefreshTicketsAsync();
    }

    private async void ResetFilter_Click(object sender, RoutedEventArgs e)
    {
        StatusFilter.SelectedIndex = 0;
        PriorityFilter.SelectedIndex = 0;
        PerformerFilter.SelectedIndex = 0;
        CreatedFromFilter.SelectedDate = null;
        CreatedToFilter.SelectedDate = null;
        await RefreshTicketsAsync();
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        await ReloadAllAsync();
    }

    private async void CreateTicket_Click(object sender, RoutedEventArgs e)
    {
        await EnsureReferenceDataAsync();
        var window = new TicketEditWindow(_service, _employees, _equipment) { Owner = this };
        if (window.ShowDialog() == true)
        {
            await RefreshTicketsAsync();
        }
    }

    private async void EditTicket_Click(object sender, RoutedEventArgs e)
    {
        var row = SelectedTicketOrWarn();
        if (row is null)
        {
            return;
        }

        await EnsureReferenceDataAsync();
        var window = new TicketEditWindow(_service, _employees, _equipment, row.Ticket) { Owner = this };
        if (window.ShowDialog() == true)
        {
            await RefreshTicketsAsync();
        }
    }

    private async void ChangeStatus_Click(object sender, RoutedEventArgs e)
    {
        var row = SelectedTicketOrWarn();
        if (row is null)
        {
            return;
        }

        var allowed = _transitions.GetAllowedTransitions(row.Ticket.Status);
        if (allowed.Count == 0)
        {
            MessageBox.Show(this, "Заявка находится в терминальном статусе, переходы недоступны.",
                "Смена статуса", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        await EnsureReferenceDataAsync();
        var window = new StatusChangeWindow(_service, row.Ticket, allowed, _employees) { Owner = this };
        if (window.ShowDialog() == true)
        {
            await RefreshTicketsAsync();
        }
    }

    private async void AssignExecutor_Click(object sender, RoutedEventArgs e)
    {
        var row = SelectedTicketOrWarn();
        if (row is null)
        {
            return;
        }

        await EnsureReferenceDataAsync();
        var window = new AssignExecutorWindow(_service, row.Ticket, _employees) { Owner = this };
        if (window.ShowDialog() == true)
        {
            await RefreshTicketsAsync();
        }
    }

    private async void ShowHistory_Click(object sender, RoutedEventArgs e)
    {
        var row = SelectedTicketOrWarn();
        if (row is null)
        {
            return;
        }

        try
        {
            var history = await _service.GetHistoryAsync(row.Ticket.Id);
            var window = new HistoryWindow(row.Ticket, history) { Owner = this };
            window.ShowDialog();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async void SoftDeleteEmployee_Click(object sender, RoutedEventArgs e)
    {
        if (EmployeesGrid.SelectedItem is not EmployeeRow row)
        {
            MessageBox.Show(this, "Выберите сотрудника.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var confirm = MessageBox.Show(this,
            $"Пометить сотрудника «{row.Fio}» как удалённого?",
            "Мягкое удаление",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _service.SoftDeleteEmployeeAsync(row.Id);
            await RefreshDirectoriesAsync();
            MessageBox.Show(this, "Сотрудник помечен как удалённый.", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async void BuildReport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var statistics = await _service.GetStatisticsAsync();
            var overdue = await _service.GetOverdueTicketsAsync();

            StatusReportGrid.ItemsSource = statistics.CountByStatus;
            OverdueGrid.ItemsSource = overdue.Select(t => new TicketRow(t)).ToList();

            var average = statistics.AverageResolutionHours is double hours
                ? $"{hours:F1} ч"
                : "нет закрытых заявок";
            ReportInfoText.Text =
                $"Всего заявок: {statistics.TotalCount}   |   Среднее время решения: {average}   |   Просрочено: {statistics.OverdueCount}";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void TicketsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        UpdateActionState();
    }

    private void UpdateActionState()
    {
        var selected = TicketsGrid.SelectedItem as TicketRow;
        var hasSelection = selected is not null;
        var isTerminal = selected is not null &&
                         selected.Ticket.Status is Status.Closed or Status.Cancelled;

        EditButton.IsEnabled = hasSelection && !isTerminal;
        ChangeStatusButton.IsEnabled = hasSelection && !isTerminal;
        AssignButton.IsEnabled = hasSelection && !isTerminal;
        HistoryButton.IsEnabled = hasSelection;
    }

    private TicketRow? SelectedTicketOrWarn()
    {        if (TicketsGrid.SelectedItem is TicketRow row)
        {
            return row;
        }

        MessageBox.Show(this, "Выберите заявку в списке.", "Операция",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private void ShowError(Exception ex)
    {
        var message = ex is DomainException or NotFoundException
            ? ex.Message
            : "Не удалось выполнить операцию.\n" + ex.Message;

        StatusText.Text = message.Replace("\n", " ");
        MessageBox.Show(this, message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
