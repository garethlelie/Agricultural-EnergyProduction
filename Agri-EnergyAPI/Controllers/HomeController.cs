using Microsoft.AspNetCore.Mvc;

namespace Agri_EnergyAPI.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("GetInformation")]
        public IActionResult GetInformation()
        {
            return Ok("This is the farmer");
        }
    }
}
