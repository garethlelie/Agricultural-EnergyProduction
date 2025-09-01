using Agri_EnergyAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agri_EnergyAPI.Controllers
{
    // Defines the route pattern for this controller as "api/farmer"
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerController : ControllerBase
    {
        // Dependency-injected database context
        private readonly AgriEnergyDBContext _agriEnergyDBContext;

        // Constructor receives the DB context through dependency injection
        public FarmerController(AgriEnergyDBContext agriEnergyDBContext)
        {
            _agriEnergyDBContext = agriEnergyDBContext;
        }

        #region Farmers

        /// <summary>
        /// GET: api/farmer
        /// Retrieves a list of all farmers.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Farmer>>> GetAllFarmers()
        {
            return await _agriEnergyDBContext.Farmers.ToListAsync();
        }

        /// <summary>
        /// GET: api/farmer/{id}
        /// Retrieves a single farmer by ID.
        /// </summary>
        /// <param name="id">The ID of the farmer.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Farmer>> GetFarmerByID(int id)
        {
            var farmer = await _agriEnergyDBContext.Farmers.FindAsync(id);

            // Return 404 if no matching farmer is found
            if (farmer == null)
                return NotFound();

            return farmer;
        }

        /// <summary>
        /// POST: api/farmer
        /// Creates a new farmer record.
        /// </summary>
        /// <param name="farmer">The farmer data to create.</param>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Farmer>> CreateFarmer(Farmer farmer)
        {
            // Validate the incoming data model
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Add the new farmer to the database and save changes
            _agriEnergyDBContext.Farmers.Add(farmer);
            await _agriEnergyDBContext.SaveChangesAsync();

            // Return a 201 response with the location of the new resource
            return CreatedAtAction(nameof(GetFarmerByID), new { id = farmer.FarmerID }, farmer);
        }

        /// <summary>
        /// PUT: api/farmer/{id}
        /// Updates an existing farmer record.
        /// </summary>
        /// <param name="id">The ID of the farmer to update.</param>
        /// <param name="farmer">The updated farmer object.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateFarmer(int id, Farmer farmer)
        {
            // Check if the route ID matches the farmer object's ID
            if (id != farmer.FarmerID)
                return BadRequest();

            // Mark the farmer entity as modified
            _agriEnergyDBContext.Entry(farmer).State = EntityState.Modified;

            try
            {
                // Attempt to save changes
                await _agriEnergyDBContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Check if the farmer still exists
                if (!FarmerExists(id))
                    return NotFound();

                // If other concurrency issue, rethrow
                throw;
            }

            // Return 204 No Content on successful update
            return NoContent();
        }

        /// <summary>
        /// DELETE: api/farmer/{id}
        /// Deletes a farmer record by ID.
        /// </summary>
        /// <param name="id">The ID of the farmer to delete.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFarmer(int id)
        {
            // Attempt to find the farmer by ID
            var farmer = await _agriEnergyDBContext.Farmers.FindAsync(id);
            if (farmer == null)
                return NotFound();

            // Remove and save changes
            _agriEnergyDBContext.Farmers.Remove(farmer);
            await _agriEnergyDBContext.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Helper method to check if a farmer exists by ID.
        /// </summary>
        private bool FarmerExists(int id)
        {
            return _agriEnergyDBContext.Farmers.Any(e => e.FarmerID == id);
        }

        #endregion
    }
}
