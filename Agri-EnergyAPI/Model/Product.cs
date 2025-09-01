using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Agri_EnergyAPI.Model
{
    // Represents a product entity in the Agri-Energy system
    public class Product
    {
        // Primary key for the product
        [Key]
        public int ProductID { get; set; }

        // Foreign key linking the product to a specific farmer (required for the user)
        [Required]
        public int FarmerID { get; set; }

        // Name of the product (required, max 50 characters for the user)
        [Required]
      
        public string ProductName { get; set; }

        // Category/type of the product (e.g., Vegetables, Grains, etc.) (required, max 50 characters for the user)
        [Required]
      
        public string ProductCategory { get; set; }

        // The date associated with the product (e.g., harvest or listing date) (required, must be a valid date)
        [Required]
        [DataType(DataType.Date)]
        public DateTime ProductDate { get; set; }

        // Navigation property to the related Farmer entity
        // Marked as nullable in case the relationship isn't needed during serialization
        // JsonIgnore prevents circular references when returning JSON
        //(Kudriavtsev, 2023)
        [ForeignKey("FarmerID")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Farmer? Farmer { get; set; }
    }
}

//References:
//Kudriavtsev, S. (2023, May 23). how to use [jsonignore] when serializing a collection of derived types - stack overflow. How to use [JsonIgnore] when serializing a collection of derived types. https://stackoverflow.com/questions/74462028/how-to-use-jsonignore-when-serializing-a-collection-of-derived-types (Accessed 5/14/2025)