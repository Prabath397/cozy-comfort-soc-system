using CozyComfort.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(ICozyComfortService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts() => Ok(service.GetProducts());

    [HttpGet("{id:int}")]
    public IActionResult GetProduct(int id)
    {
        var product = service.GetProduct(id);
        return product is null ? NotFound() : Ok(product);
    }
}
