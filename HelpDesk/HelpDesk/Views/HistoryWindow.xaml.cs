using System.Windows;
using HelpDesk.Core.Domain;

namespace HelpDesk.Views;

public partial class HistoryWindow : Window
{
    public HistoryWindow(Ticket ticket, IReadOnlyList<TicketStatusHistoryEntry> history)
    {
        InitializeComponent();
        HeaderText.Text = $"Заявка №{ticket.Id}: {ticket.Title}";
        HistoryGrid.ItemsSource = history.Select(h => new HistoryRow(h)).ToList();
    }

    private sealed class HistoryRow
    {
        public HistoryRow(TicketStatusHistoryEntry entry)
        {
            DateChangedLocal = entry.DateChanged.ToLocalTime();
            FromStatus = entry.FirstStatus;
            ToStatus = entry.LastStatus;
            AuthorName = entry.AuthorName ?? $"#{entry.AuthorChange}";
        }

        public DateTimeOffset DateChangedLocal { get; }

        public Status FromStatus { get; }

        public Status ToStatus { get; }

        public string AuthorName { get; }
    }
}
