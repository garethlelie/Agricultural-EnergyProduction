using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Agri_EnergyMVC.Models
{
    // Represents a Product in the Agri-Energy system
    public class Product
    {
        // Primary key for the Product table
        [Key]
        public int ProductID { get; set; }

        // Foreign key linking to the Farmer who owns this product
        [Required]
        public int FarmerID { get; set; }

        // Name of the product (required)
        [Required]
        public string ProductName { get; set; }

        // Category/type of the product (e.g., Fruits, Vegetables) (required)
        [Required]
        public string ProductCategory { get; set; }

        // Date associated with the product (e.g., harvest or listing date) (required)
        [Required]
        [DataType(DataType.Date)]
        public DateTime ProductDate { get; set; }

        // Navigation property representing the Farmer who owns the product
        // Enables access to Farmer data via navigation (e.g., Product.Farmer.FarmerName)
        [ForeignKey("FarmerID")]
        public Farmer Farmer { get; set; }
    }
}
