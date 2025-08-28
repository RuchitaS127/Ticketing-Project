using System.Text.Json.Serialization;

namespace SupportTicketAPI.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [JsonIgnore] // never return password hash in API response
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Customer"; // Customer, Agent, Admin

    // Navigation
    public ICollection<Ticket>? Tickets { get; set; }
    public ICollection<Comment>? Comments { get; set; }
}
