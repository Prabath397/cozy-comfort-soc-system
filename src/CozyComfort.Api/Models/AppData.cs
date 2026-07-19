namespace CozyComfort.Api.Models;

public sealed class AppData
{
    public List<BlanketModel> BlanketModels { get; set; } = [];
    public List<InventoryItem> Inventory { get; set; } = [];
    public List<CustomerOrder> Orders { get; set; } = [];
    public List<ServiceRequest> Requests { get; set; } = [];
    public List<NotificationMessage> Notifications { get; set; } = [];
}
