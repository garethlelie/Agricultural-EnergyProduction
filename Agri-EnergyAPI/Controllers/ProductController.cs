// API: ProductController.cs
using Agri_EnergyAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Agri_EnergyAPI.Controllers
{
    // API controller for managing Product entities
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        // Injected database context
        private readonly AgriEnergyDBContext _agriEnergyDBContext;

        // Constructor that accepts the database context via dependency injection
        public ProductController(AgriEnergyDBContext agriEnergyDBContext)
        {
            _agriEnergyDBContext = agriEnergyDBContext;
        }

        #region Products

        /// <summary>
        /// GET: api/product
        /// Retrieves all products from the database.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
        {
            try
            {
                var products = await _agriEnergyDBContext.Products.ToListAsync();
                return products;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetAllProducts: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// GET: api/product/{id}
        /// Retrieves a specific product by ID.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Product>> GetProductByID(int id)
        {
            try
            {
                var product = await _agriEnergyDBContext.Products.FindAsync(id);
                if (product == null)
                    return NotFound();

                // Optionally load the related farmer entity
                if (product.FarmerID > 0)
                {
                    await _agriEnergyDBContext.Entry(product)
                        .Reference(p => p.Farmer)
                        .LoadAsync();
                }

                return product;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in GetProductByID: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// POST: api/product
        /// Creates a new product in the database.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            try
            {
                // Log the received product data
                Debug.WriteLine($"Received product data: ProductName={product.ProductName}, FarmerID={product.FarmerID}, Category={product.ProductCategory}");

                // Prevent EF from tracking related entities from client input
                product.Farmer = null;

                // Validate the input model
                if (!ModelState.IsValid)
                {
                    // Log validation errors
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Debug.WriteLine($"Validation error: {error.ErrorMessage}");
                    }
                    return BadRequest(ModelState);
                }

                // Check if FarmerID is provided
                if (product.FarmerID <= 0)
                {
                    Debug.WriteLine("FarmerID is required and must be greater than 0");
                    return BadRequest("FarmerID is required and must be greater than 0");
                }

                // Ensure that the FarmerID refers to an existing farmer
                var farmerExists = await _agriEnergyDBContext.Farmers.AnyAsync(f => f.FarmerID == product.FarmerID);
                if (!farmerExists)
                {
                    Debug.WriteLine($"Farmer with ID {product.FarmerID} does not exist.");
                    return NotFound($"Farmer with ID {product.FarmerID} does not exist.");
                }

                Debug.WriteLine($"Adding product: {product.ProductName}, FarmerID: {product.FarmerID}");

                _agriEnergyDBContext.Products.Add(product);
                await _agriEnergyDBContext.SaveChangesAsync();

                Debug.WriteLine($"Product saved successfully with ID: {product.ProductID}");

                // Return 201 Created with reference to GetProductByID
                return CreatedAtAction(nameof(GetProductByID), new { id = product.ProductID }, product);
            }
            catch (DbUpdateException dbEx)
            {
                Debug.WriteLine($"Database error in CreateProduct: {dbEx.Message}");
                if (dbEx.InnerException != null)
                    Debug.WriteLine($"Inner exception: {dbEx.InnerException.Message}");
                return StatusCode(500, $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in CreateProduct: {ex.Message}");
                if (ex.InnerException != null)
                    Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// PUT: api/product/{id}
        /// Updates an existing product.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            try
            {
                // Ensure route ID matches body ID
                if (id != product.ProductID)
                    return BadRequest();

                // Prevent circular references
                product.Farmer = null;

                // Ensure product exists before updating
                if (!ProductExists(id))
                    return NotFound();

                // Validate FarmerID
                if (product.FarmerID > 0)
                {
                    var farmerExists = await _agriEnergyDBContext.Farmers.AnyAsync(f => f.FarmerID == product.FarmerID);
                    if (!farmerExists)
                        return NotFound($"Farmer with ID {product.FarmerID} does not exist.");
                }

                // Mark entity as modified and save
                _agriEnergyDBContext.Entry(product).State = EntityState.Modified;
                await _agriEnergyDBContext.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If product no longer exists after concurrency conflict
                if (!ProductExists(id))
                    return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in UpdateProduct: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// DELETE: api/product/{id}
        /// Deletes a product by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _agriEnergyDBContext.Products.FindAsync(id);
                if (product == null)
                    return NotFound();

                _agriEnergyDBContext.Products.Remove(product);
                await _agriEnergyDBContext.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in DeleteProduct: {ex.Message}");
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// GET: api/product/count
        /// Returns the total number of products in the database.
        /// </summary>
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetProductCount()
        {
            return await _agriEnergyDBContext.Products.CountAsync();
        }

        /// <summary>
        /// Helper method to check if a product exists by ID.
        /// </summary>
        private bool ProductExists(int id)
        {
            return _agriEnergyDBContext.Products.Any(e => e.ProductID == id);
        }

        #endregion
    }
}

//References:
//Dale, K. (2024, February 29). C# - net core API: Purpose of producesresponsetype - stack overflow. Net Core API: Purpose of ProducesResponseType. https://stackoverflow.com/questions/57678813/net-core-api-purpose-of-producesresponsetype (Accessed 5/14/2025)