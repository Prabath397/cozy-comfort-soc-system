using CozyComfort.Api.Dtos;
using CozyComfort.Api.Models;
using CozyComfort.Api.Services;

var store = new MemoryStore();
var service = new CozyComfortService(store);

Assert(service.GetProducts().Count == 1, "Seed product should be available.");

var immediateOrder = service.CreateOrder(new CreateOrderRequest("Test Customer", "test@example.com", 1, 2));
Assert(immediateOrder.Status == "Confirmed", "Seller stock order should confirm immediately.");
Assert(service.GetInventory("Seller").Single().Quantity == 1, "Seller stock should decrease after immediate order.");

var escalatedOrder = service.CreateOrder(new CreateOrderRequest("Large Customer", "large@example.com", 1, 20));
Assert(escalatedOrder.Status == "WaitingForDistributor", "Large order should wait for distributor.");

var distributorRequest = service.GetRequests("Distributor", "Pending").Single();
service.ApproveRequest(distributorRequest.Id, "Approved in automated test.");
Assert(service.GetOrder(escalatedOrder.Id)?.Status == "Confirmed", "Distributor approval should confirm linked order.");
Assert(service.GetInventory("Distributor").Single().Quantity == 80, "Distributor stock should decrease after approval.");

Console.WriteLine("All Cozy Comfort service tests passed.");

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

internal sealed class MemoryStore : IDataStore
{
    private AppData _data = new()
    {
        BlanketModels =
        [
            new BlanketModel
            {
                Id = 1,
                Name = "Test Blanket",
                Material = "Cotton",
                Size = "Queen",
                Price = 10m,
                ProductionCapacityPerDay = 50,
                LeadTimeDays = 2
            }
        ],
        Inventory =
        [
            new InventoryItem { Id = 1, OwnerType = "Seller", OwnerName = "Seller", BlanketModelId = 1, Quantity = 3 },
            new InventoryItem { Id = 2, OwnerType = "Distributor", OwnerName = "Distributor", BlanketModelId = 1, Quantity = 100 },
            new InventoryItem { Id = 3, OwnerType = "Manufacturer", OwnerName = "Manufacturer", BlanketModelId = 1, Quantity = 200 }
        ]
    };

    public AppData Read() => _data;

    public void Write(AppData data) => _data = data;
}
