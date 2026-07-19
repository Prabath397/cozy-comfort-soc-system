using CozyComfort.Api.Dtos;
using CozyComfort.Api.Models;

namespace CozyComfort.Api.Services;

public sealed class CozyComfortService(IDataStore store) : ICozyComfortService
{
    public IReadOnlyList<BlanketModel> GetProducts() => store.Read().BlanketModels;

    public BlanketModel? GetProduct(int id) => store.Read().BlanketModels.FirstOrDefault(p => p.Id == id);

    public IReadOnlyList<InventoryItem> GetInventory(string? ownerType)
    {
        var query = store.Read().Inventory.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(ownerType))
        {
            query = query.Where(i => i.OwnerType.Equals(ownerType, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderBy(i => i.OwnerType).ThenBy(i => i.BlanketModelId).ToList();
    }

    public InventoryItem? UpdateInventory(string ownerType, int blanketModelId, int quantity)
    {
        var data = store.Read();
        var item = FindInventory(data, ownerType, blanketModelId);
        if (item is null)
        {
            return null;
        }

        item.Quantity = Math.Max(0, quantity);
        store.Write(data);
        return item;
    }

    public CustomerOrder CreateOrder(CreateOrderRequest request)
    {
        if (request.Quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        var data = store.Read();
        var product = data.BlanketModels.FirstOrDefault(p => p.Id == request.BlanketModelId)
            ?? throw new InvalidOperationException("Blanket model was not found.");

        var order = new CustomerOrder
        {
            Id = NextId(data.Orders.Select(o => o.Id)),
            CustomerName = request.CustomerName.Trim(),
            CustomerEmail = request.CustomerEmail.Trim(),
            BlanketModelId = request.BlanketModelId,
            Quantity = request.Quantity,
            TotalAmount = product.Price * request.Quantity,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var sellerInventory = FindInventory(data, "Seller", request.BlanketModelId);
        if (sellerInventory is not null && sellerInventory.Quantity >= request.Quantity)
        {
            sellerInventory.Quantity -= request.Quantity;
            order.Status = "Confirmed";
            order.Message = "Seller stock was available. Customer order confirmed immediately.";
            order.CustomerNotified = true;
            AddNotification(data, "Seller", "New confirmed order", $"Order #{order.Id} was fulfilled from seller stock.");
        }
        else
        {
            order.Status = "WaitingForDistributor";
            order.Message = "Seller stock is insufficient. A distributor request was created automatically.";
            order.CustomerNotified = false;
            data.Requests.Add(new ServiceRequest
            {
                Id = NextId(data.Requests.Select(r => r.Id)),
                SourceRole = "Seller",
                TargetRole = "Distributor",
                BlanketModelId = request.BlanketModelId,
                Quantity = request.Quantity,
                RelatedOrderId = order.Id,
                Status = "Pending",
                Notes = "Customer order requires distributor stock confirmation.",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            AddNotification(data, "Seller", "Order needs stock", $"Order #{order.Id} needs {request.Quantity} units from the distributor.");
            AddNotification(data, "Distributor", "New seller request", $"Seller requested {request.Quantity} units of {product.Name}.");
        }

        data.Orders.Add(order);
        store.Write(data);
        return order;
    }

    public IReadOnlyList<CustomerOrder> GetOrders() => store.Read().Orders.OrderByDescending(o => o.CreatedAt).ToList();

    public CustomerOrder? GetOrder(int id) => store.Read().Orders.FirstOrDefault(o => o.Id == id);

    public CustomerOrder? NotifyCustomer(int id, string? message)
    {
        var data = store.Read();
        var order = data.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return null;
        }

        order.CustomerNotified = true;
        order.Message = string.IsNullOrWhiteSpace(message) ? order.Message : message.Trim();
        order.UpdatedAt = DateTime.UtcNow;
        AddNotification(data, "Seller", "Customer notified", $"Customer was updated for order #{order.Id}.");
        store.Write(data);
        return order;
    }

    public ServiceRequest CreateRequest(CreateServiceRequest request)
    {
        if (request.Quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        var data = store.Read();
        if (data.BlanketModels.All(p => p.Id != request.BlanketModelId))
        {
            throw new InvalidOperationException("Blanket model was not found.");
        }

        var serviceRequest = new ServiceRequest
        {
            Id = NextId(data.Requests.Select(r => r.Id)),
            SourceRole = request.SourceRole.Trim(),
            TargetRole = request.TargetRole.Trim(),
            BlanketModelId = request.BlanketModelId,
            Quantity = request.Quantity,
            RelatedOrderId = request.RelatedOrderId,
            Notes = request.Notes?.Trim() ?? string.Empty,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        data.Requests.Add(serviceRequest);
        AddNotification(data, serviceRequest.TargetRole, "New service request", $"{serviceRequest.SourceRole} requested {serviceRequest.Quantity} units.");
        store.Write(data);
        return serviceRequest;
    }

    public IReadOnlyList<ServiceRequest> GetRequests(string? role, string? status)
    {
        var query = store.Read().Requests.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(r =>
                r.SourceRole.Equals(role, StringComparison.OrdinalIgnoreCase) ||
                r.TargetRole.Equals(role, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderByDescending(r => r.CreatedAt).ToList();
    }

    public ServiceRequest? GetRequest(int id) => store.Read().Requests.FirstOrDefault(r => r.Id == id);

    public ServiceRequest? ApproveRequest(int id, string? notes)
    {
        var data = store.Read();
        var request = data.Requests.FirstOrDefault(r => r.Id == id);
        if (request is null)
        {
            return null;
        }

        if (request.TargetRole.Equals("Distributor", StringComparison.OrdinalIgnoreCase))
        {
            ApproveDistributorRequest(data, request, notes);
        }
        else if (request.TargetRole.Equals("Manufacturer", StringComparison.OrdinalIgnoreCase))
        {
            ApproveManufacturerRequest(data, request, notes);
        }
        else
        {
            request.Status = "Approved";
            request.Notes = AppendNotes(request.Notes, notes ?? "Request approved.");
        }

        request.UpdatedAt = DateTime.UtcNow;
        store.Write(data);
        return request;
    }

    public ServiceRequest? RejectRequest(int id, string? notes)
    {
        var data = store.Read();
        var request = data.Requests.FirstOrDefault(r => r.Id == id);
        if (request is null)
        {
            return null;
        }

        request.Status = "Rejected";
        request.Notes = AppendNotes(request.Notes, notes ?? "Request rejected.");
        request.UpdatedAt = DateTime.UtcNow;

        if (request.RelatedOrderId is int orderId)
        {
            var order = data.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order is not null)
            {
                order.Status = "Rejected";
                order.Message = $"Stock request rejected by {request.TargetRole}.";
                order.UpdatedAt = DateTime.UtcNow;
            }
        }

        AddNotification(data, request.SourceRole, "Request rejected", $"{request.TargetRole} rejected request #{request.Id}.");
        store.Write(data);
        return request;
    }

    public IReadOnlyList<NotificationMessage> GetNotifications(string? role)
    {
        var query = store.Read().Notifications.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(n => n.Role.Equals(role, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderByDescending(n => n.CreatedAt).ToList();
    }

    public void MarkNotificationRead(int id)
    {
        var data = store.Read();
        var notification = data.Notifications.FirstOrDefault(n => n.Id == id);
        if (notification is null)
        {
            return;
        }

        notification.IsRead = true;
        store.Write(data);
    }

    private static void ApproveDistributorRequest(AppData data, ServiceRequest request, string? notes)
    {
        var distributorInventory = FindInventory(data, "Distributor", request.BlanketModelId);
        var product = data.BlanketModels.First(p => p.Id == request.BlanketModelId);

        if (distributorInventory is not null && distributorInventory.Quantity >= request.Quantity)
        {
            distributorInventory.Quantity -= request.Quantity;
            request.Status = "Approved";
            request.Notes = AppendNotes(request.Notes, notes ?? "Distributor stock allocated to seller/customer order.");
            ConfirmRelatedOrder(data, request, "Distributor stock allocated. Seller can confirm the customer order.");
            AddNotification(data, "Seller", "Distributor approved request", $"Request #{request.Id} for {product.Name} was approved.");
            return;
        }

        request.Status = "Escalated";
        request.Notes = AppendNotes(request.Notes, "Distributor stock is insufficient. Request escalated to manufacturer.");
        var manufacturerRequest = new ServiceRequest
        {
            Id = NextId(data.Requests.Select(r => r.Id)),
            SourceRole = "Distributor",
            TargetRole = "Manufacturer",
            BlanketModelId = request.BlanketModelId,
            Quantity = request.Quantity,
            RelatedOrderId = request.RelatedOrderId,
            Status = "Pending",
            Notes = $"Escalated from distributor request #{request.Id}.",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        data.Requests.Add(manufacturerRequest);
        AddNotification(data, "Manufacturer", "Distributor needs factory stock", $"Request #{manufacturerRequest.Id}: {request.Quantity} units of {product.Name}.");
        AddNotification(data, "Seller", "Request escalated", $"Distributor escalated request #{request.Id} to the manufacturer.");
    }

    private static void ApproveManufacturerRequest(AppData data, ServiceRequest request, string? notes)
    {
        var manufacturerInventory = FindInventory(data, "Manufacturer", request.BlanketModelId);
        var product = data.BlanketModels.First(p => p.Id == request.BlanketModelId);

        if (manufacturerInventory is not null && manufacturerInventory.Quantity >= request.Quantity)
        {
            manufacturerInventory.Quantity -= request.Quantity;
            request.Status = "Approved";
            request.Notes = AppendNotes(request.Notes, notes ?? "Manufacturer stock allocated.");
            ConfirmRelatedOrder(data, request, "Manufacturer stock allocated through distributor. Customer order confirmed.");
            AddNotification(data, "Distributor", "Manufacturer approved stock", $"Factory approved request #{request.Id} for {product.Name}.");
            AddNotification(data, "Seller", "Factory stock confirmed", $"Manufacturer confirmed stock for order #{request.RelatedOrderId}.");
            return;
        }

        var leadDays = Math.Max(product.LeadTimeDays, (int)Math.Ceiling((double)request.Quantity / Math.Max(1, product.ProductionCapacityPerDay)));
        request.Status = "ApprovedWithLeadTime";
        request.Notes = AppendNotes(request.Notes, notes ?? $"Stock requires production. Estimated lead time: {leadDays} days.");

        if (request.RelatedOrderId is int orderId)
        {
            var order = data.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order is not null)
            {
                order.Status = "ConfirmedWithLeadTime";
                order.Message = $"Factory will produce the blanket order. Estimated lead time: {leadDays} days.";
                order.UpdatedAt = DateTime.UtcNow;
            }
        }

        AddNotification(data, "Distributor", "Factory provided lead time", $"Request #{request.Id} needs production. Lead time: {leadDays} days.");
        AddNotification(data, "Seller", "Customer lead time available", $"Factory provided a lead time for order #{request.RelatedOrderId}: {leadDays} days.");
    }

    private static void ConfirmRelatedOrder(AppData data, ServiceRequest request, string message)
    {
        if (request.RelatedOrderId is not int orderId)
        {
            return;
        }

        var order = data.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null)
        {
            return;
        }

        order.Status = "Confirmed";
        order.Message = message;
        order.CustomerNotified = false;
        order.UpdatedAt = DateTime.UtcNow;
    }

    private static InventoryItem? FindInventory(AppData data, string ownerType, int blanketModelId)
    {
        return data.Inventory.FirstOrDefault(i =>
            i.OwnerType.Equals(ownerType, StringComparison.OrdinalIgnoreCase) &&
            i.BlanketModelId == blanketModelId);
    }

    private static void AddNotification(AppData data, string role, string title, string message)
    {
        data.Notifications.Add(new NotificationMessage
        {
            Id = NextId(data.Notifications.Select(n => n.Id)),
            Role = role,
            Title = title,
            Message = message,
            CreatedAt = DateTime.UtcNow
        });
    }

    private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

    private static string AppendNotes(string existing, string addition)
    {
        if (string.IsNullOrWhiteSpace(existing))
        {
            return addition;
        }

        return $"{existing} | {addition}";
    }
}
