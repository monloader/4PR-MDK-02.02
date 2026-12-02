using System.Windows;
using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;

namespace HelpDesk.Views;

public partial class TicketEditWindow : Window
{
    private readonly TicketService _service;
    private readonly Ticket? _ticket;

    private sealed class EquipmentChoice
    {
        public EquipmentChoice(int? id, string title)
        {
            Id = id;
            Title = title;
        }

        public int? Id { get; }

        public string Title { get; }
    }

    public TicketEditWindow(
        TicketService service,
        IReadOnlyList<Employee> employees,
        IReadOnlyList<Equipment> equipment,
        Ticket? ticket = null)
    {
        InitializeComponent();
        _service = service;
        _ticket = ticket;

        AuthorBox.ItemsSource = employees;
        AuthorBox.DisplayMemberPath = nameof(Employee.Fio);
        AuthorBox.SelectedValuePath = nameof(Employee.Id);

        var equipmentChoices = new List<EquipmentChoice> { new(null, "— без оборудования —") };
        equipmentChoices.AddRange(equipment.Select(e => new EquipmentChoice(e.Id, $"{e.InventoryNumber} — {e.Name}")));
        EquipmentBox.ItemsSource = equipmentChoices;
        EquipmentBox.DisplayMemberPath = nameof(EquipmentChoice.Title);
        EquipmentBox.SelectedValuePath = nameof(EquipmentChoice.Id);

        PriorityBox.ItemsSource = Enum.GetValues<Priority>();

        if (ticket is null)
        {
            Title = "Новая заявка";
            AuthorBox.SelectedIndex = employees.Count > 0 ? 0 : -1;
            EquipmentBox.SelectedIndex = 0;
            PriorityBox.SelectedItem = Priority.Normal;
        }
        else
        {
            Title = $"Заявка №{ticket.Id}";
            AuthorBox.SelectedValue = ticket.Author;
            EquipmentBox.SelectedValue = ticket.Equipment;
            PriorityBox.SelectedItem = ticket.Priority;
            TitleBox.Text = ticket.Title;
            DescriptionBox.Text = ticket.Description;
            if (ticket.Status is Status.Closed or Status.Cancelled)
            {
                TitleBox.IsReadOnly = true;
                DescriptionBox.IsReadOnly = true;
                SaveButton.IsEnabled = false;
            }
        }
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (AuthorBox.SelectedValue is not int authorId)
        {
            MessageBox.Show(this, "Выберите автора заявки.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var equipmentId = EquipmentBox.SelectedValue as int?;
        var priority = PriorityBox.SelectedItem is Priority selected ? selected : Priority.Normal;
        var description = string.IsNullOrWhiteSpace(DescriptionBox.Text) ? null : DescriptionBox.Text;

        try
        {
            if (_ticket is null)
            {
                var ticket = new Ticket
                {
                    Author = authorId,
                    Equipment = equipmentId,
                    Title = TitleBox.Text,
                    Description = description,
                    Priority = priority
                };

                var id = await _service.CreateTicketAsync(ticket);
                MessageBox.Show(this, $"Заявка №{id} создана.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                await _service.UpdateTicketAsync(_ticket.Id, TitleBox.Text, description, priority, equipmentId);
            }

            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
