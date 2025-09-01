using Agri_EnergyMVC.Models;
using Agri_EnergyMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Agri_EnergyMVC.Controllers
{
    [Authorize(Roles = "Farmer,Employee")]
    public class FarmerController : Controller
    {
        private readonly FarmerService _farmerService;
        private readonly ProductService _productService;
        private readonly ILogger<FarmerController> _logger;

        public FarmerController(FarmerService farmerService, ProductService productService, ILogger<FarmerController> logger)
        {
            _farmerService = farmerService;
            _productService = productService;
            _logger = logger;
        }

        // GET: Farmer
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Index()
        {
            try
            {
                List<Farmer> farmers = await _farmerService.GetAllFarmersAsync();
                return View(farmers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving farmers list");
                TempData["ErrorMessage"] = "Failed to load farmers. Please try again later.";
                return View(new List<Farmer>());
            }
        }

        // GET: Farmer/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // If user is a farmer, get their details
            if (User.IsInRole("Farmer") && int.TryParse(User.FindFirstValue("FarmerID"), out int farmerId))
            {
                var farmer = await _farmerService.GetFarmerByIdAsync(farmerId);
                if (farmer != null)
                {
                    ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
                    ViewBag.FarmerID = farmer.FarmerID;
                }
            }

            return View("FarmerDashboard");
        }

        // GET: Farmer/Profile
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Profile()
        {
            try
            {
                if (int.TryParse(User.FindFirstValue("FarmerID"), out int farmerId))
                {
                    var farmer = await _farmerService.GetFarmerByIdAsync(farmerId);
                    if (farmer == null)
                    {
                        return NotFound();
                    }
                    return View(farmer);
                }

                return RedirectToAction("AccessDenied", "Accounts");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving farmer profile");
                TempData["ErrorMessage"] = "Failed to load profile. Please try again later.";
                return RedirectToAction("Dashboard");
            }
        }

        // GET: Farmer/Create
        [Authorize(Roles = "Employee")]
        public IActionResult CreateFarmer()
        {
            return View();
        }

        // POST: Farmer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> CreateFarmer(Farmer farmer)
        {
            if (!ModelState.IsValid)
            {
                return View(farmer);
            }

            try
            {
                var success = await _farmerService.CreateFarmerAsync(farmer);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to create farmer. Please check the provided information.");
                    return View(farmer);
                }

                TempData["SuccessMessage"] = "Farmer created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating farmer");
                ModelState.AddModelError("", "An error occurred while creating the farmer. Please try again.");
                return View(farmer);
            }
        }

        // GET: Farmer/Edit/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> EditFarmer(int id)
        {
            try
            {
                var farmer = await _farmerService.GetFarmerByIdAsync(id);
                if (farmer == null)
                {
                    return NotFound();
                }
                return View(farmer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving farmer for edit");
                TempData["ErrorMessage"] = "Failed to load farmer details. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Farmer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> EditFarmer(int id, Farmer farmer)
        {
            if (id != farmer.FarmerID)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(farmer);
            }

            try
            {
                var success = await _farmerService.UpdateFarmerAsync(farmer);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to update farmer. Please check the provided information.");
                    return View(farmer);
                }

                TempData["SuccessMessage"] = "Farmer updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating farmer");
                ModelState.AddModelError("", "An error occurred while updating the farmer. Please try again.");
                return View(farmer);
            }
        }

        // GET: Farmer/Delete/5
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> DeleteFarmer(int id)
        {
            try
            {
                var farmer = await _farmerService.GetFarmerByIdAsync(id);
                if (farmer == null)
                {
                    return NotFound();
                }
                return View(farmer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving farmer for deletion");
                TempData["ErrorMessage"] = "Failed to load farmer details. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Farmer/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Check if farmer has products
                var products = await _productService.GetProductsByFarmerIdAsync(id);
                if (products.Any())
                {
                    TempData["ErrorMessage"] = "Cannot delete farmer with existing products. Please delete their products first.";
                    return RedirectToAction(nameof(Index));
                }

                var success = await _farmerService.DeleteFarmerAsync(id);
                if (!success)
                {
                    TempData["ErrorMessage"] = "Failed to delete farmer.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Farmer deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting farmer");
                TempData["ErrorMessage"] = "An error occurred while deleting the farmer. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}