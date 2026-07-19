using CozyComfort.Api.Dtos;
using CozyComfort.Api.Models;

namespace CozyComfort.Api.Services;

public interface ICozyComfortService
{
    IReadOnlyList<BlanketModel> GetProducts();
    BlanketModel? GetProduct(int id);
    IReadOnlyList<InventoryItem> GetInventory(string? ownerType);
    InventoryItem? UpdateInventory(string ownerType, int blanketModelId, int quantity);
    CustomerOrder CreateOrder(CreateOrderRequest request);
    IReadOnlyList<CustomerOrder> GetOrders();
    CustomerOrder? GetOrder(int id);
    CustomerOrder? NotifyCustomer(int id, string? message);
    ServiceRequest CreateRequest(CreateServiceRequest request);
    IReadOnlyList<ServiceRequest> GetRequests(string? role, string? status);
    ServiceRequest? GetRequest(int id);
    ServiceRequest? ApproveRequest(int id, string? notes);
    ServiceRequest? RejectRequest(int id, string? notes);
    IReadOnlyList<NotificationMessage> GetNotifications(string? role);
    void MarkNotificationRead(int id);
}
