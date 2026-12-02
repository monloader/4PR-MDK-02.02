using System.Windows;
using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;

namespace HelpDesk.Views;

public partial class StatusChangeWindow : Window
{
    private readonly TicketService _service;
    private readonly Ticket _ticket;

    public StatusChangeWindow(
        TicketService service,
        Ticket ticket,
        IReadOnlyList<Status> allowedTransitions,
        IReadOnlyList<Employee> employees)
    {
        InitializeComponent();
        _service = service;
        _ticket = ticket;

        TicketInfoText.Text = $"Заявка №{ticket.Id}: {ticket.Title}";
        CurrentStatusText.Text = ticket.Status.ToString();

        NewStatusBox.ItemsSource = allowedTransitions;
        NewStatusBox.SelectedIndex = 0;

        EmployeeBox.ItemsSource = employees;
        EmployeeBox.DisplayMemberPath = nameof(Employee.Fio);
        EmployeeBox.SelectedValuePath = nameof(Employee.Id);
        EmployeeBox.SelectedIndex = employees.Count > 0 ? 0 : -1;
    }

    private async void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (NewStatusBox.SelectedItem is not Status newStatus)
        {
            MessageBox.Show(this, "Выберите новый статус.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (EmployeeBox.SelectedValue is not int employeeId)
        {
            MessageBox.Show(this, "Выберите сотрудника, который меняет статус.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await _service.ChangeStatusAsync(_ticket.Id, newStatus, employeeId);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
