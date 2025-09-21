using Microsoft.AspNetCore.Mvc;

namespace BTH1.controller
{
    [ApiController]
    [Route("api/[controller]")]

    public class HelloController : ControllerBase
    {
        // Get: api/hello
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "xin chào" });
        }
    }
}
