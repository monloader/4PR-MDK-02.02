using System.Windows;
using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;

namespace HelpDesk.Views;

public partial class AssignExecutorWindow : Window
{
    private readonly TicketService _service;
    private readonly Ticket _ticket;

    public AssignExecutorWindow(TicketService service, Ticket ticket, IReadOnlyList<Employee> employees)
    {
        InitializeComponent();
        _service = service;
        _ticket = ticket;

        TicketInfoText.Text = $"Заявка №{ticket.Id}: {ticket.Title}";

        EmployeeBox.ItemsSource = employees;
        EmployeeBox.DisplayMemberPath = nameof(Employee.Fio);
        EmployeeBox.SelectedValuePath = nameof(Employee.Id);
        EmployeeBox.SelectedValue = ticket.Performer;
        if (EmployeeBox.SelectedIndex < 0 && employees.Count > 0)
        {
            EmployeeBox.SelectedIndex = 0;
        }
    }

    private async void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (EmployeeBox.SelectedValue is not int employeeId)
        {
            MessageBox.Show(this, "Выберите исполнителя.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await _service.AssignExecutorAsync(_ticket.Id, employeeId);
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
