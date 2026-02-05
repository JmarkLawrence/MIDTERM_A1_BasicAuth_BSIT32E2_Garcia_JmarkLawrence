using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MIDTERM_A1_BasicAuth_BSIT32E2_Ga_RonanJustine.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var temp = HttpContext.User;
            // We know user exists because Middleware verified it
            return Ok("You have accessed the Secure Data!");
        }
    }
}
