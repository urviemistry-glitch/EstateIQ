using Asp.Versioning;
using EstateIQ.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EstateIQ.Api.Controllers;

/// <summary>
/// Infrastructure-level status endpoint. It intentionally contains no real-estate business operations.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform")]
public sealed class PlatformController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PlatformStatusResponse), StatusCodes.Status200OK)]
    public ActionResult<PlatformStatusResponse> GetPlatformStatus()
    {
        return Ok(new PlatformStatusResponse("EstateIQ", "ready", "1.0"));
    }
}
