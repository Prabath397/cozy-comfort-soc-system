using CozyComfort.Api.Dtos;
using CozyComfort.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/requests")]
public sealed class RequestsController(ICozyComfortService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetRequests([FromQuery] string? role, [FromQuery] string? status)
    {
        return Ok(service.GetRequests(role, status));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetRequest(int id)
    {
        var request = service.GetRequest(id);
        return request is null ? NotFound() : Ok(request);
    }

    [HttpPost]
    public IActionResult CreateRequest(CreateServiceRequest request)
    {
        try
        {
            var created = service.CreateRequest(request);
            return CreatedAtAction(nameof(GetRequest), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id:int}/approve")]
    public IActionResult ApproveRequest(int id, ResolveRequestDto request)
    {
        var updated = service.ApproveRequest(id, request.Notes);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpPost("{id:int}/reject")]
    public IActionResult RejectRequest(int id, ResolveRequestDto request)
    {
        var updated = service.RejectRequest(id, request.Notes);
        return updated is null ? NotFound() : Ok(updated);
    }
}
