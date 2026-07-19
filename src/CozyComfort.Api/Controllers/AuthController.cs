using CozyComfort.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private static readonly Dictionary<string, (string Password, string Role, string DisplayName)> Users = new(StringComparer.OrdinalIgnoreCase)
    {
        ["seller"] = ("seller123", "Seller", "Cozy Retail Seller Admin"),
        ["distributor"] = ("distributor123", "Distributor", "Metro Distributor Admin"),
        ["manufacturer"] = ("manufacturer123", "Manufacturer", "Cozy Comfort Manufacturer Admin")
    };

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        if (!Users.TryGetValue(request.Username, out var user) ||
            user.Password != request.Password ||
            !user.Role.Equals(request.Role, StringComparison.OrdinalIgnoreCase))
        {
            return Unauthorized(new { error = "Invalid username, password, or role." });
        }

        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        return Ok(new LoginResponse(token, request.Username, user.Role, user.DisplayName));
    }
}
