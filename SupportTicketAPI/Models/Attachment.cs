namespace SupportTicketAPI.Models;

public class Attachment
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty; // image/png, text/plain, etc.
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
}

