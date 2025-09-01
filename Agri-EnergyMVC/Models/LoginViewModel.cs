using System.ComponentModel.DataAnnotations;

namespace Agri_EnergyMVC.Models
{
    // ViewModel used for capturing login form input
    public class LoginViewModel
    {
        // Username field (required)
        // The Display attribute changes the label shown on the form
        [Required(ErrorMessage = "Username is required")]
        [Display(Name = "Username")]
        public string Username { get; set; }

        // Password field (required)
        // DataType.Password ensures the input is rendered as a password field in views
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        // Checkbox for "Remember me" option (optional)
        // Used to keep the user logged in across browser sessions
        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
