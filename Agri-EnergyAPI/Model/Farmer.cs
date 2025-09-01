using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Agri_EnergyAPI.Model
{
    // Represents a farmer in the Agri-Energy system
    public class Farmer
    {
        // Primary key for the Farmer entity
        [Key]
        public int FarmerID { get; set; }

        // Farmer's first name (required, max 50 characters)

        [Required]
        public string FarmerName { get; set; }

        // Farmer's last name (required, max 50 characters)

        [Required]
        public string FarmerLastName { get; set; }

        // Farmer's age (required, must be between 18 and 100)

        [Required]
        public int FarmerAge { get; set; }

        // Farmer's email address (required, max 50 characters)

        [Required]
        public string FarmerEmail { get; set; }

        // Farmer's physical address (required, max 50 characters)

        [Required]
        public string FarmerAddress { get; set; }

        // Farmer's username for system login (required, max 50 characters)

        [Required]
        public string FarmerUsername { get; set; }

        // Farmer's password (required, max 50 characters)

        [Required]
        public string FarmerPassword { get; set; }

        // Navigation property - make it nullable and use JsonIgnore to avoid circular references
        //(Gewarren, 2023)
        //(Kudriavtsev, 2023)
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ICollection<Product>? Products { get; set; }
    }
}

//References:
//Kudriavtsev, S. (2023, May 23). how to use [jsonignore] when serializing a collection of derived types - stack overflow. How to use [JsonIgnore] when serializing a collection of derived types. https://stackoverflow.com/questions/74462028/how-to-use-jsonignore-when-serializing-a-collection-of-derived-types (Accessed 5/14/2025)
//Gewarren. (2023, May 26).How to ignore properties with System.text.json - .NET. https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/ignore-properties (Accessed 5/14/2025)