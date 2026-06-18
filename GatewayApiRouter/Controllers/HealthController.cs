namespace GatewayApiRouter.Controllers;

using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Health check controller for the Gateway API Router
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Returns health status of the gateway
    /// </summary>
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { status = "Gateway is running", timestamp = DateTime.UtcNow });
    }
}
