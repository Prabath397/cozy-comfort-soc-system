namespace CozyComfort.Api.Models;

public sealed class NotificationMessage
{
    public int Id { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
