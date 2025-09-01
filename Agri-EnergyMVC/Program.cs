using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Agri_EnergyMVC.Services;
using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

// Create the WebApplication builder with default settings
var builder = WebApplication.CreateBuilder(args);

// ================================
// Authentication Configuration
// ================================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Path to the login page if user is not authenticated
        options.LoginPath = "/Accounts/Login";

        // Path to redirect after logout
        options.LogoutPath = "/Accounts/Logout";

        // Path shown when user is authenticated but not authorized
        options.AccessDeniedPath = "/Accounts/AccessDenied";

        // Prevents client-side scripts from accessing the cookie
        options.Cookie.HttpOnly = true;

        // Ensures cookies are only sent in same-site requests
        options.Cookie.SameSite = SameSiteMode.Strict;

        // Ensures cookies are only sent over HTTPS
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

// ================================
// Authorization Configuration
// ================================
builder.Services.AddAuthorization(options =>
{
    // Define a policy that requires the "Employee" role
    options.AddPolicy("RequireEmployeeRole", policy => policy.RequireRole("Employee"));

    // Define a policy that requires the "Farmer" role
    options.AddPolicy("RequireFarmerRole", policy => policy.RequireRole("Farmer"));
});

// ================================
// MVC and Controller Services
// ================================
// Adds support for MVC controllers and views
builder.Services.AddControllersWithViews();

// ================================
// HttpClient Configuration for APIs
// ================================

// Configure HttpClient for ProductService
builder.Services.AddHttpClient<ProductService>(client =>
{
    client.BaseAddress = new Uri("http://api-agrienergy-service:8080/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure HttpClient for FarmerService
builder.Services.AddHttpClient<FarmerService>(client =>
{
    client.BaseAddress = new Uri("http://api-agrienergy-service:8080/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure HttpClient for EmployeeService
builder.Services.AddHttpClient<EmployeeService>(client =>
{
    client.BaseAddress = new Uri("http://api-agrienergy-service:8080/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Register services in the dependency injection container
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<FarmerService>();
builder.Services.AddScoped<EmployeeService>();

// Optionally add a default HttpClient for other API calls
builder.Services.AddHttpClient();

// ================================
// Build the application
// ================================
var app = builder.Build();

// ================================
// Configure the HTTP request pipeline
// ================================

if (app.Environment.IsDevelopment())
{
    // Use detailed error page in development
    app.UseDeveloperExceptionPage();
}
else
{
    // Use generic error handling in production
    app.UseExceptionHandler("/Home/Error");

    // Add HTTP Strict Transport Security header
    app.UseHsts();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Serve static files from wwwroot (e.g., CSS, JS, images)
app.UseStaticFiles();

// Enable routing for controllers
app.UseRouting();

// Enable authentication middleware (must come before UseAuthorization)
app.UseAuthentication();

// Enable authorization middleware
app.UseAuthorization();

// Define the default route for MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Run the application
app.Run();
