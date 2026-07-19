using CozyComfort.Api.Data;
using CozyComfort.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CozyComfort.Api.Services;

public sealed class SqlDataStore(IDbContextFactory<CozyComfortDbContext> contextFactory) : IDataStore
{
    public AppData Read()
    {
        using var context = contextFactory.CreateDbContext();

        return new AppData
        {
            BlanketModels = context.BlanketModels.AsNoTracking().OrderBy(product => product.Id).ToList(),
            Inventory = context.InventoryItems.AsNoTracking().OrderBy(item => item.Id).ToList(),
            Orders = context.CustomerOrders.AsNoTracking().OrderBy(order => order.Id).ToList(),
            Requests = context.ServiceRequests.AsNoTracking().OrderBy(request => request.Id).ToList(),
            Notifications = context.NotificationMessages.AsNoTracking().OrderBy(message => message.Id).ToList()
        };
    }

    public void Write(AppData data)
    {
        using var context = contextFactory.CreateDbContext();
        using var transaction = context.Database.BeginTransaction();

        context.NotificationMessages.RemoveRange(context.NotificationMessages);
        context.ServiceRequests.RemoveRange(context.ServiceRequests);
        context.CustomerOrders.RemoveRange(context.CustomerOrders);
        context.InventoryItems.RemoveRange(context.InventoryItems);
        context.BlanketModels.RemoveRange(context.BlanketModels);
        context.SaveChanges();

        context.BlanketModels.AddRange(data.BlanketModels);
        context.InventoryItems.AddRange(data.Inventory);
        context.CustomerOrders.AddRange(data.Orders);
        context.ServiceRequests.AddRange(data.Requests);
        context.NotificationMessages.AddRange(data.Notifications);
        context.SaveChanges();

        transaction.Commit();
    }
}
