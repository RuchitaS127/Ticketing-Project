namespace SupportTicketAPI.DTOs;

public class TicketUpdateDto
{
    public string Status { get; set; } = "Open"; // Open, In Progress, Resolved, Closed
    public int? AssignedAgentId { get; set; } // Admin/Agent can assign agent
}
