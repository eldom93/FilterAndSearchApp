using Microsoft.AspNetCore.Mvc;

namespace FilterAndSearch.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilterController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] string q)
        {
            return Ok(new { Message = $"You searched for '{q}'" });
        }
    }
}
