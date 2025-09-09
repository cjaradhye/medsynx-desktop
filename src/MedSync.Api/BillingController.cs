using Microsoft.AspNetCore.Mvc;
using MedSync.Common;

namespace MedSync.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            // Placeholder: return empty list
            return Ok(new List<Billing>());
        }
    }
}
