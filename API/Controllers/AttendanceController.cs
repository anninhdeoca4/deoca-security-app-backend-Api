using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        [HttpPost("checkin")]
        public IActionResult CheckIn([FromForm] IFormFile photo)
        {
            return Ok(photo.FileName);
        }
    }
}
