using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("gateway")]
public sealed class GatewayController : ControllerBase
{
    [Authorize]
    [HttpGet("me")]
    public ActionResult GetMe()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        var email =
            User.FindFirstValue(ClaimTypes.Email) ??
            User.FindFirstValue("email");

        var role =     
        User.FindFirstValue(ClaimTypes.Role) ??
        User.FindFirstValue("role");

        return Ok(new
        {
            id = userId,
            email,
            role
        });
    }
}