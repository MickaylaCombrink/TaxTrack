using Microsoft.AspNetCore.Mvc;

namespace TaxTrack.Api.Controllers;

[ApiController]
[Route("api/about")]            // the new address
public class AboutController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { name = "TaxTrack", version = "1.0" });      // 200 OK + JSON
    }
}