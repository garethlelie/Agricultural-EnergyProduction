using Agri_EnergyMVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Agri_EnergyMVC.Services;

namespace Agri_EnergyMVC.Controllers
{
    // Controller that manages login, logout, and access control for Farmers and Employees
    public class AccountsController : Controller
    {
        private readonly FarmerService _farmerService;
        private readonly EmployeeService _employeeService;
        private readonly ILogger<AccountsController> _logger;

        // Constructor for dependency injection
        public AccountsController(FarmerService farmerService, EmployeeService employeeService,
            ILogger<AccountsController> logger)
        {
            _farmerService = farmerService;
            _employeeService = employeeService;
            _logger = logger;
        }

        // GET: /Accounts/Login
        // Displays the login view
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Accounts/Login
        // Authenticates the user (Farmer or Employee) based on the credentials
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Attempt to authenticate as a Farmer
            var farmer = await AuthenticateFarmer(model.Username, model.Password);
            if (farmer != null)
            {
                await SignInAsFarmer(farmer);
                _logger.LogInformation("Farmer {Username} logged in at {Time}", model.Username, DateTime.UtcNow);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Dashboard", "Farmer");
            }

            // Attempt to authenticate as an Employee
            var employee = await AuthenticateEmployee(model.Username, model.Password);
            if (employee != null)
            {
                await SignInAsEmployee(employee);
                _logger.LogInformation("Employee {Username} logged in at {Time}", model.Username, DateTime.UtcNow);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Dashboard", "Employee");
            }

            // If both authentications fail
            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        }

        // GET: /Accounts/Logout
        // Signs the user out of the session
        public async Task<IActionResult> Logout()
        {
            //(Khan, 2023)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("User logged out at {Time}", DateTime.UtcNow);
            return RedirectToAction("Index", "Home");
        }

        // GET: /Accounts/AccessDenied
        // Returns the access denied view when the user attempts to access unauthorized resources
        public IActionResult AccessDenied()
        {
            return View();
        }

        #region Helper Methods

        /// <summary>
        /// Authenticates a Farmer using username and password.
        /// </summary>
        private async Task<Farmer> AuthenticateFarmer(string username, string password)
        {
            try
            {
                // In production, this should be replaced with secure password validation and hashing
                var farmers = await _farmerService.GetAllFarmersAsync();
                return farmers.FirstOrDefault(f =>
                    f.FarmerUsername.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    f.FarmerPassword.Equals(password));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error authenticating farmer");
                return null;
            }
        }

        /// <summary>
        /// Authenticates an Employee using username and password.
        /// </summary>
        //(Khan, 2023)
        private async Task<Employee> AuthenticateEmployee(string username, string password)
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                return employees.FirstOrDefault(e =>
                    e.EmployeeUsername.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    e.EmployeePassword.Equals(password));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error authenticating employee");
                return null;
            }
        }

        /// <summary>
        /// Signs in the authenticated Farmer and sets claims and cookie.
        /// </summary>
        private async Task SignInAsFarmer(Farmer farmer)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, farmer.FarmerUsername),
                new Claim(ClaimTypes.GivenName, farmer.FarmerName),
                new Claim(ClaimTypes.Surname, farmer.FarmerLastName),
                new Claim(ClaimTypes.Email, farmer.FarmerEmail),
                new Claim(ClaimTypes.Role, "Farmer"),
                new Claim("FarmerID", farmer.FarmerID.ToString())
            };

            //(Khan, 2023)
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(3) // Session expires in 3 hours
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        /// <summary>
        /// Signs in the authenticated Employee and sets claims and cookie.
        /// </summary>
        private async Task SignInAsEmployee(Employee employee)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, employee.EmployeeUsername),
                new Claim(ClaimTypes.GivenName, employee.EmployeeName),
                new Claim(ClaimTypes.Surname, employee.EmployeeLastName),
                new Claim(ClaimTypes.Email, employee.EmployeeEmail),
                new Claim(ClaimTypes.Role, "Employee"),
                new Claim("EmployeeID", employee.EmployeeID.ToString())
            };

            //(Khan, 2023)
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(3)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        #endregion
    }
}



//References:
//Dev. (2024, July 20). Power of authentication and authorization in .net - role, policy, claim-based authorizations. https://dotnetfullstackdev.medium.com/power-of-authentication-and-authorization-in-net-role-policy-claim-based-authorizations-5f26f5c915a1 (Accessed 5-13-2025)
//w3schools. (n.d.). W3.CSS Templates. https://www.w3schools.com/w3css/w3css_templates.asp (Accessed 5/13/2025)
//Khan, S. M. A. (2023, May 31). Cookie authentication in ASP.NET Core. Cookie Authentication In Asp.Net Core. https://dev.to/sardarmudassaralikhan/cookie-authentication-in-aspnet-core-web-api-49ic (Accessed 5-13-2025)
//Sharma, A. K. (2021, May 17). Cookie authentication in ASP.NET Core. Cookie Authentication In ASP.NET Core. https://www.c-sharpcorner.com/article/cookie-authentication-in-asp-net-core/ (Accessed 5-13-2025)
//Microsoft. (n.d.). Use cookie authentication without ASP.NET core identity. https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-9.0 (Accessed 5-13-2025)     
//Dotnet-Bot. (n.d.). CookieAuthenticationDefaults Class.https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.cookies.cookieauthenticationdefaults?view=aspnetcore-9.0 (Accessed 5-13-2025)