using Agri_EnergyAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agri_EnergyAPI.Controllers
{
    // Defines this class as an API controller and sets the route to api/employee
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        // Reference to the database context for interacting with the database
        private readonly AgriEnergyDBContext _agriEnergyDBContext;

        // Constructor that injects the database context via dependency injection
        public EmployeeController(AgriEnergyDBContext agriEnergyDBContext)
        {
            _agriEnergyDBContext = agriEnergyDBContext;
        }

        #region Employees

        // GET: api/employee
        // Returns a list of all employees from the database
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployees()
        {
            return await _agriEnergyDBContext.Employees.ToListAsync();
        }

        // GET: api/employee/{id}
        // Returns a specific employee based on the provided ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployeeByID(int id)
        {
            var employee = await _agriEnergyDBContext.Employees.FindAsync(id);

            // Return 404 Not Found if the employee does not exist
            if (employee == null)
                return NotFound();

            return employee;
        }

        // POST: api/employee
        // Creates a new employee record in the database
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            _agriEnergyDBContext.Employees.Add(employee);
            await _agriEnergyDBContext.SaveChangesAsync();

            // Returns 201 Created with the location of the new resource
            return CreatedAtAction(nameof(GetEmployeeByID), new { id = employee.EmployeeID }, employee);
        }

        // POST: api/employee/{id}
        // Updates an existing employee based on the provided ID and data
        [HttpPost("{id}")]
        public async Task<ActionResult<Employee>> UpdateEmployee(int id, Employee employee)
        {
            // Return 400 Bad Request if the URL ID does not match the body ID
            if (id != employee.EmployeeID)
                return BadRequest();

            // Mark the entity as modified
            _agriEnergyDBContext.Entry(employee).State = EntityState.Modified;

            try
            {
                await _agriEnergyDBContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Check if the employee still exists
                if (!_agriEnergyDBContext.Employees.Any(e => e.EmployeeID == id))
                    return NotFound();

                // Re-throw if it's another concurrency issue
                throw;
            }

            // Return 204 No Content on success
            return NoContent();
        }

        // DELETE: api/employee/{id}
        //Fix API Gareth
        // Deletes an employee from the database
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _agriEnergyDBContext.Employees.FindAsync(id);

            // Return 404 Not Found if the employee doesn't exist
            if (employee == null)
                return NotFound();

            _agriEnergyDBContext.Employees.Remove(employee);
            await _agriEnergyDBContext.SaveChangesAsync();

            // Return 204 No Content after successful deletion
            return NoContent();
        }

        #endregion
    }
}
