using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecurityApi.Controllers;

[ApiController]
[Route("api")]
public class ProfileController : ControllerBase
{
    [Authorize]
    [HttpGet("profile")]
    public IActionResult Profile() => Ok(new { User = User.Identity?.Name, Role = User.Claims.FirstOrDefault(c => c.Type.EndsWith("/role"))?.Value });

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin() => Ok(new { Message = "Admin access granted." });
}
