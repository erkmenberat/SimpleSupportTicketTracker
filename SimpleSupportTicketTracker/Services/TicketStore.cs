using SimpleSupportTicketTracker.Models;

namespace SimpleSupportTicketTracker.Services;

public class TicketStore
{
    private readonly List<SupportTicket> tickets =
    [
        new()
        {
            Id = 1,
            Title = "Login funktioniert nicht",
            Description = "Benutzer kann sich nach Passwortwechsel nicht anmelden.",
            Requester = "Anna Berger",
            Status = TicketStatus.Open,
            Priority = TicketPriority.High,
            CreatedAt = new DateTime(2025, 4, 14, 9, 15, 0)
        },
        new()
        {
            Id = 2,
            Title = "Drucker im Support-Raum offline",
            Description = "Der Netzwerkdrucker antwortet nicht mehr auf Druckaufträge.",
            Requester = "Max Steiner",
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Medium,
            CreatedAt = new DateTime(2025, 4, 16, 13, 30, 0)
        },
        new()
        {
            Id = 3,
            Title = "E-Mail-Signatur aktualisieren",
            Description = "Neue Telefonnummer soll in die Standardsignatur aufgenommen werden.",
            Requester = "Julia Nowak",
            Status = TicketStatus.Resolved,
            Priority = TicketPriority.Low,
            CreatedAt = new DateTime(2025, 4, 10, 16, 45, 0)
        }
    ];

    private int nextId = 4;

    public event Action? TicketsChanged;

    public IReadOnlyList<SupportTicket> GetTickets() =>
        tickets.OrderByDescending(ticket => ticket.CreatedAt).ToList();

    public SupportTicket? GetTicket(int ticketId) =>
        tickets.FirstOrDefault(ticket => ticket.Id == ticketId);

    public void AddTicket(SupportTicket ticket)
    {
        ticket.Id = nextId++;
        ticket.CreatedAt = DateTime.Now;
        tickets.Add(ticket);
        NotifyChanged();
    }

    public void UpdateStatus(int ticketId, TicketStatus status)
    {
        var ticket = tickets.FirstOrDefault(ticket => ticket.Id == ticketId);

        if (ticket is null)
        {
            return;
        }

        ticket.Status = status;
        NotifyChanged();
    }

    public void UpdateTicket(SupportTicket updatedTicket)
    {
        var ticket = tickets.FirstOrDefault(ticket => ticket.Id == updatedTicket.Id);

        if (ticket is null)
        {
            return;
        }

        ticket.Title = updatedTicket.Title;
        ticket.Description = updatedTicket.Description;
        ticket.Requester = updatedTicket.Requester;
        ticket.Status = updatedTicket.Status;
        ticket.Priority = updatedTicket.Priority;
        NotifyChanged();
    }

    public void DeleteTicket(int ticketId)
    {
        var ticket = tickets.FirstOrDefault(ticket => ticket.Id == ticketId);

        if (ticket is null)
        {
            return;
        }

        tickets.Remove(ticket);
        NotifyChanged();
    }

    private void NotifyChanged() => TicketsChanged?.Invoke();
}
