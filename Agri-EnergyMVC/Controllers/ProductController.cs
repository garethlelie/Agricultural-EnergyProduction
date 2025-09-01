using Agri_EnergyMVC.Models;
using Agri_EnergyMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Agri_EnergyMVC.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ProductService _productService;
        private readonly FarmerService _farmerService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(ProductService productService, FarmerService farmerService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _farmerService = farmerService;
            _logger = logger;
        }

        // GET: product
        public async Task<IActionResult> Index(string category = null, DateTime? startDate = null, DateTime? endDate = null, int? farmerId = null)
        {
            try
            {
                List<Product> products = await _productService.GetAllProductsAsync();

                if (!string.IsNullOrEmpty(category))
                {
                    products = products.Where(p => p.ProductCategory.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
                    ViewBag.CurrentCategory = category;
                }

                if (startDate.HasValue)
                {
                    products = products.Where(p => p.ProductDate >= startDate.Value).ToList();
                    ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
                }

                if (endDate.HasValue)
                {
                    products = products.Where(p => p.ProductDate <= endDate.Value).ToList();
                    ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
                }

                if (farmerId.HasValue)
                {
                    products = products.Where(p => p.FarmerID == farmerId.Value).ToList();
                    ViewBag.FarmerId = farmerId.Value;

                    var farmer = await _farmerService.GetFarmerByIdAsync(farmerId.Value);
                    if (farmer != null)
                    {
                        ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
                    }
                }
                else if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId))
                    {
                        products = products.Where(p => p.FarmerID == currentFarmerId).ToList();
                        ViewBag.FarmerId = currentFarmerId;

                        var farmer = await _farmerService.GetFarmerByIdAsync(currentFarmerId);
                        if (farmer != null)
                        {
                            ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
                        }
                    }
                }

                ViewBag.Categories = new SelectList(products.Select(p => p.ProductCategory).Distinct().ToList());

                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                TempData["ErrorMessage"] = "Failed to load products. Please try again later.";
                return View(new List<Product>());
            }
        }

        // GET: product/farmer/5
        [Authorize(Roles = "Employee,Farmer")]
        public async Task<IActionResult> FarmerProducts(int id)
        {
            try
            {
                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId) && currentFarmerId != id)
                        return RedirectToAction("AccessDenied", "Accounts");
                }

                var farmer = await _farmerService.GetFarmerByIdAsync(id);
                if (farmer == null)
                    return NotFound();

                var products = await _productService.GetProductsByFarmerIdAsync(id);
                ViewBag.FarmerId = id;
                ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
                ViewBag.Categories = new SelectList(products.Select(p => p.ProductCategory).Distinct());

                return View("Index", products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving farmer products");
                TempData["ErrorMessage"] = "Failed to load farmer products.";
                return RedirectToAction("Index", "Farmer");
            }
        }

        // GET: product/Create
        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> CreateProduct(int farmerId = 0)
        {
            try
            {
                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId))
                    {
                        if (farmerId > 0 && farmerId != currentFarmerId)
                            return RedirectToAction("AccessDenied", "Accounts");

                        farmerId = currentFarmerId;
                    }
                }

                if (farmerId > 0)
                {
                    var farmer = await _farmerService.GetFarmerByIdAsync(farmerId);
                    if (farmer != null)
                    {
                        ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
                        return View(new Product { FarmerID = farmerId, ProductDate = DateTime.Today });
                    }
                }

                if (User.IsInRole("Employee"))
                {
                    var farmers = await _farmerService.GetAllFarmersAsync();
                    ViewBag.Farmers = new SelectList(farmers, "FarmerID", "FarmerName");
                }

                return View(new Product { ProductDate = DateTime.Today });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error preparing product creation form");
                TempData["ErrorMessage"] = "Failed to load product creation form.";
                return RedirectToAction("Index");
            }
        }

        // ✅ POST: Create product and show success message + redirect
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            try
            {
                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId))
                        product.FarmerID = currentFarmerId;
                }

                if (!ModelState.IsValid)
                {
                    await SetupCreateProductViewBag(product);
                    return View(product);
                }

                if (product.FarmerID <= 0)
                {
                    ModelState.AddModelError("FarmerID", "Please select a valid farmer.");
                    await SetupCreateProductViewBag(product);
                    return View(product);
                }

                product.Farmer = null;
                var success = await _productService.CreateProductAsync(product);

                if (!success)
                {
                    ModelState.AddModelError("", "Failed to create product.");
                    await SetupCreateProductViewBag(product);
                    return View(product);
                }

                // ✅ Success message & redirection
                TempData["SuccessMessage"] = $"Product '{product.ProductName}' was created successfully!";

                if (product.FarmerID > 0)
                    return RedirectToAction("FarmerProducts", new { id = product.FarmerID });

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                ModelState.AddModelError("", "An error occurred while creating the product.");
                await SetupCreateProductViewBag(product);
                return View(product);
            }
        }

        private async Task SetupCreateProductViewBag(Product product)
        {
            if (product.FarmerID > 0)
            {
                var farmer = await _farmerService.GetFarmerByIdAsync(product.FarmerID);
                if (farmer != null)
                    ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
            }
            else if (User.IsInRole("Employee"))
            {
                var farmers = await _farmerService.GetAllFarmersAsync();
                ViewBag.Farmers = new SelectList(farmers, "FarmerID", "FarmerName");
            }
        }

        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> EditProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                    return NotFound();

                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId) && product.FarmerID != currentFarmerId)
                        return RedirectToAction("AccessDenied", "Accounts");
                }

                var farmer = await _farmerService.GetFarmerByIdAsync(product.FarmerID);
                if (farmer != null)
                    ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product for edit");
                TempData["ErrorMessage"] = "Failed to load product.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> EditProduct(int id, Product product)
        {
            try
            {
                if (id != product.ProductID)
                    return NotFound();

                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId) && product.FarmerID != currentFarmerId)
                        return RedirectToAction("AccessDenied", "Accounts");
                }

                if (!ModelState.IsValid)
                {
                    var farmer = await _farmerService.GetFarmerByIdAsync(product.FarmerID);
                    if (farmer != null)
                        ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";
                    return View(product);
                }

                product.Farmer = null;

                var success = await _productService.UpdateProductAsync(product);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to update product.");
                    return View(product);
                }

                TempData["SuccessMessage"] = "Product updated successfully!";
                return RedirectToAction("FarmerProducts", new { id = product.FarmerID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product");
                ModelState.AddModelError("", "An error occurred.");
                return View(product);
            }
        }

        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                    return NotFound();

                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId) && product.FarmerID != currentFarmerId)
                        return RedirectToAction("AccessDenied", "Accounts");
                }

                var farmer = await _farmerService.GetFarmerByIdAsync(product.FarmerID);
                if (farmer != null)
                    ViewBag.FarmerName = $"{farmer.FarmerName} {farmer.FarmerLastName}";

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product for deletion");
                TempData["ErrorMessage"] = "Failed to load product for deletion.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                    return NotFound();

                if (User.IsInRole("Farmer"))
                {
                    if (int.TryParse(User.FindFirstValue("FarmerID"), out int currentFarmerId) && product.FarmerID != currentFarmerId)
                        return RedirectToAction("AccessDenied", "Accounts");
                }

                var success = await _productService.DeleteProductAsync(id);
                if (!success)
                {
                    TempData["ErrorMessage"] = "Failed to delete product.";
                    return RedirectToAction("FarmerProducts", new { id = product.FarmerID });
                }

                TempData["SuccessMessage"] = "Product deleted successfully!";
                return RedirectToAction("FarmerProducts", new { id = product.FarmerID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product");
                TempData["ErrorMessage"] = "An error occurred while deleting the product.";
                return RedirectToAction("Index");
            }
        }
    }
}
