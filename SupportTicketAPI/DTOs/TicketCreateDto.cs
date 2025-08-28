namespace SupportTicketAPI.DTOs;

public class TicketCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Low"; // Low, Medium, High, Urgent
}
