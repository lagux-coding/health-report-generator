using CDMEDTECH.api.Common;
using Microsoft.AspNetCore.Mvc;

namespace CDMEDTECH.api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(ApiResponse.Ok(new { status = "ok" }, "Healthy"));
}
