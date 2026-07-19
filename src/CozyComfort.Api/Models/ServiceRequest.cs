namespace CozyComfort.Api.Models;

public sealed class ServiceRequest
{
    public int Id { get; set; }
    public string SourceRole { get; set; } = string.Empty;
    public string TargetRole { get; set; } = string.Empty;
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
    public int? RelatedOrderId { get; set; }
    public string Status { get; set; } = "Pending";
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
