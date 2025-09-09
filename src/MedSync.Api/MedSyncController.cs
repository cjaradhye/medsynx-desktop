using Microsoft.AspNetCore.Mvc;

namespace MedSync.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedSyncController : ControllerBase
    {
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok("MedSync API is running.");
        }
    }
}
