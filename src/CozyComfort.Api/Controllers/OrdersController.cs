using CozyComfort.Api.Dtos;
using CozyComfort.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(ICozyComfortService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetOrders() => Ok(service.GetOrders());

    [HttpGet("{id:int}")]
    public IActionResult GetOrder(int id)
    {
        var order = service.GetOrder(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public IActionResult CreateOrder(CreateOrderRequest request)
    {
        try
        {
            var order = service.CreateOrder(request);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:int}/notify")]
    public IActionResult NotifyCustomer(int id, NotifyCustomerRequest request)
    {
        var order = service.NotifyCustomer(id, request.Message);
        return order is null ? NotFound() : Ok(order);
    }
}
