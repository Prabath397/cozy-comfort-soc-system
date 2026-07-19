using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/docs")]
public sealed class DocsController : ControllerBase
{
    [HttpGet("endpoints")]
    public IActionResult GetDocs()
    {
        return Ok(new
        {
            name = "Cozy Comfort SOC API",
            version = "1.0",
            baseUrl = "/api",
            endpoints = new[]
            {
                new { method = "GET", path = "/api/products", description = "List all blanket models displayed on the seller website." },
                new { method = "GET", path = "/api/products/{id}", description = "Get one blanket model by ID." },
                new { method = "GET", path = "/api/inventory?ownerType=Seller", description = "List inventory. ownerType can be Seller, Distributor, or Manufacturer." },
                new { method = "PUT", path = "/api/inventory/{ownerType}/{blanketModelId}", description = "Update inventory quantity for an owner and product." },
                new { method = "POST", path = "/api/orders", description = "Create customer order. API checks seller stock and creates distributor request when needed." },
                new { method = "GET", path = "/api/orders", description = "List customer orders for seller dashboard." },
                new { method = "POST", path = "/api/orders/{id}/notify", description = "Mark customer as notified by seller." },
                new { method = "GET", path = "/api/requests?role=Distributor&status=Pending", description = "List service requests for dashboards." },
                new { method = "POST", path = "/api/requests", description = "Create manual seller/distributor/manufacturer service request." },
                new { method = "POST", path = "/api/requests/{id}/approve", description = "Approve request and move stock workflow forward." },
                new { method = "POST", path = "/api/requests/{id}/reject", description = "Reject request and update linked order if available." },
                new { method = "GET", path = "/api/notifications?role=Seller", description = "List notifications for a dashboard role." },
                new { method = "POST", path = "/api/auth/login", description = "Demo login for dashboard users." }
            }
        });
    }
}
