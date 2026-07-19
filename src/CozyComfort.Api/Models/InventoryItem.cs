namespace CozyComfort.Api.Models;

public sealed class InventoryItem
{
    public int Id { get; set; }
    public string OwnerType { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int BlanketModelId { get; set; }
    public int Quantity { get; set; }
}
