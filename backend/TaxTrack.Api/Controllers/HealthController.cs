// An endpoint is an address your frontend calls. A controller is the C# class that answers it.
using Microsoft.AspNetCore.Mvc;

namespace TaxTrack.Api.Controllers;

[ApiController]             //marks this class as an API controller
[Route("api/health")]       //the address
public class HealthController : ControllerBase
{
    [HttpGet]               // runs on a GET request
    public IActionResult Get()
    {
        return Ok(new { status = "TaxTrack is running" });      // 200 OK +JSON
    }
}