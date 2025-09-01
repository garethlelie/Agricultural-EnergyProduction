using System.ComponentModel.DataAnnotations;

namespace Agri_EnergyMVC.Models
{
    // Represents a Farmer in the Agri-Energy system
    public class Farmer
    {
        // Primary key for the Farmer table
        [Key]
        public int FarmerID { get; set; }

        // Farmer's first name (required)
        [Required]
        public string FarmerName { get; set; }

        // Farmer's last name (required)
        [Required]
        public string FarmerLastName { get; set; }

        // Farmer's age (required)
        [Required]
        public int FarmerAge { get; set; }

        // Farmer's email address (required)
        [Required]
        public string FarmerEmail { get; set; }

        // Farmer's physical address (required)
        [Required]
        public string FarmerAddress { get; set; }

        // Farmer's unique username used for login (required)
        [Required]
        public string FarmerUsername { get; set; }

        // Farmer's password (required)
        // This should be hashed in real-world applications for security
        [Required]
        public string FarmerPassword { get; set; }

        // Navigation property to list of products related to the farmer
        // Uncomment if you want to enable EF relationship mapping
        // public ICollection<Product> Products { get; set; }
    }
}
