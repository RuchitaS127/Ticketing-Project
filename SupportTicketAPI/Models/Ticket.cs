using System.Net.Mail;
namespace SupportTicketAPI.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Open"; // Open, In Progress, Resolved, Closed
    public string Priority { get; set; } = "Low"; // Low, Medium, High, Urgent
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    // Foreign Keys
    public int CustomerId { get; set; }
    public User? Customer { get; set; }

    public int? AssignedAgentId { get; set; }
    public User? AssignedAgent { get; set; }

    // Navigation
    public ICollection<Comment>? Comments { get; set; }
    public ICollection<Attachment>? Attachments { get; set; }
}
