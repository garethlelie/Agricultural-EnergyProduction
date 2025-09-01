using Agri_EnergyMVC.Models;
using Agri_EnergyMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agri_EnergyMVC.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _employeeService;
        private readonly FarmerService _farmerService;
        private readonly ProductService _productService;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(EmployeeService employeeService, FarmerService farmerService,
            ProductService productService, ILogger<EmployeeController> logger)
        {
            _employeeService = employeeService;
            _farmerService = farmerService;
            _productService = productService;
            _logger = logger;
        }

        // GET: Employee
        public async Task<IActionResult> Index()
        {
            try
            {
                List<Employee> employees = await _employeeService.GetAllEmployeesAsync();
                return View(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employees list");
                TempData["ErrorMessage"] = "Failed to load employees. Please try again later.";
                return View(new List<Employee>());
            }
        }

        // GET: Employee/Dashboard
        public IActionResult Dashboard()
        {
            // Get employee name from claims
            ViewBag.EmployeeName = $"{User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value} {User.FindFirst(System.Security.Claims.ClaimTypes.Surname)?.Value}";
            return View("EmployeeDashboard");
        }

        // GET: Employee/ViewFarmers
        public async Task<IActionResult> ViewFarmers()
        {
            try
            {
                List<Farmer> farmers = await _farmerService.GetAllFarmersAsync();
                return View("FarmerView", farmers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving farmers list");
                TempData["ErrorMessage"] = "Failed to load farmers. Please try again later.";
                return RedirectToAction("Dashboard");
            }
        }

        // GET: Employee/ViewProducts
        public async Task<IActionResult> ViewProducts(string category = null, DateTime? startDate = null, DateTime? endDate = null, int? farmerId = null)
        {
            // This is a shortcut to the Product controller's index action
            return RedirectToAction("Index", "Product", new { category, startDate, endDate, farmerId });
        }

        // GET: Employee/FarmerProducts/{id}
        public async Task<IActionResult> FarmerProducts(int id)
        {
            // This is a shortcut to the Product controller's FarmerProducts action
            return RedirectToAction("FarmerProducts", "Product", new { id });
        }

        // GET: Employee/Profile
        public async Task<IActionResult> Profile()
        {
            try
            {
                if (int.TryParse(User.FindFirst("EmployeeID")?.Value, out int employeeId))
                {
                    var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);
                    if (employee == null)
                    {
                        return NotFound();
                    }
                    return View(employee);
                }

                return RedirectToAction("AccessDenied", "Accounts");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee profile");
                TempData["ErrorMessage"] = "Failed to load profile. Please try again later.";
                return RedirectToAction("Dashboard");
            }
        }

        // GET: Employee/Create
        public IActionResult CreateEmployee()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            try
            {
                var success = await _employeeService.CreateEmployeeAsync(employee);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to create employee");
                    return View(employee);
                }

                TempData["SuccessMessage"] = "Employee created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee");
                ModelState.AddModelError("", "An error occurred while creating the employee. Please try again.");
                return View(employee);
            }
        }

        // GET: Employee/Edit/{id}
        public async Task<IActionResult> EditEmployee(int id)
        {
            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    return NotFound();
                }
                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee for edit");
                TempData["ErrorMessage"] = "Failed to load employee details. Please try again later.";
                return RedirectToAction("Index");
            }
        }

        // POST: Employee/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEmployee(int id, Employee employee)
        {
            if (id != employee.EmployeeID)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            try
            {
                var success = await _employeeService.UpdateEmployeeAsync(employee);
                if (!success)
                {
                    ModelState.AddModelError("", "Failed to update employee");
                    return View(employee);
                }

                TempData["SuccessMessage"] = "Employee updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee");
                ModelState.AddModelError("", "An error occurred while updating the employee. Please try again.");
                return View(employee);
            }
        }

        // GET: Employee/Delete/{id}
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    return NotFound();
                }
                return View(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee for deletion");
                TempData["ErrorMessage"] = "Failed to load employee details. Please try again later.";
                return RedirectToAction("Index");
            }
        }

        // POST: Employee/Delete/{id}
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var success = await _employeeService.DeleteEmployeeAsync(id);
                if (!success)
                {
                    TempData["ErrorMessage"] = "Failed to delete employee.";
                    return RedirectToAction("Index");
                }

                TempData["SuccessMessage"] = "Employee deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee");
                TempData["ErrorMessage"] = "An error occurred while deleting the employee. Please try again.";
                return RedirectToAction("Index");
            }
        }
    }
}