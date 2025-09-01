using System.Diagnostics;
using Agri_EnergyMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Agri_EnergyMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _httpClient.GetStringAsync("http://api-agrienergy-service:8080/GetInformation");
                ViewBag.information = response;
            }
            catch (Exception ex)
            {
                ViewBag.information = "building an innovative agricultural energy connection platform";
                _logger.LogError(ex, "Error getting API information");
            }

            // Check if user is authenticated and redirect to appropriate dashboard
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Farmer"))
                {
                    return RedirectToAction("Dashboard", "Farmer");
                }
                else if (User.IsInRole("Employee"))
                {
                    return RedirectToAction("Dashboard", "Employee");
                }
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}