using System.ComponentModel.DataAnnotations;

namespace SimpleSupportTicketTracker.Models;

public class SupportTicket
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Bitte einen Titel eingeben.")]
    [StringLength(80, ErrorMessage = "Der Titel darf maximal 80 Zeichen lang sein.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bitte eine Beschreibung eingeben.")]
    [StringLength(500, ErrorMessage = "Die Beschreibung darf maximal 500 Zeichen lang sein.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bitte einen Anfragenden eingeben.")]
    [StringLength(60, ErrorMessage = "Der Name darf maximal 60 Zeichen lang sein.")]
    public string Requester { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
