using CozyComfort.Api.Dtos;
using CozyComfort.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public sealed class InventoryController(ICozyComfortService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetInventory([FromQuery] string? ownerType) => Ok(service.GetInventory(ownerType));

    [HttpPut("{ownerType}/{blanketModelId:int}")]
    public IActionResult UpdateInventory(string ownerType, int blanketModelId, UpdateInventoryRequest request)
    {
        var item = service.UpdateInventory(ownerType, blanketModelId, request.Quantity);
        return item is null ? NotFound() : Ok(item);
    }
}
