using CozyComfort.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/notifications")]
public sealed class NotificationsController(ICozyComfortService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetNotifications([FromQuery] string? role) => Ok(service.GetNotifications(role));

    [HttpPost("{id:int}/read")]
    public IActionResult MarkRead(int id)
    {
        service.MarkNotificationRead(id);
        return NoContent();
    }
}
