using System.Text;
using Agri_EnergyMVC.Models;
using Newtonsoft.Json;

namespace Agri_EnergyMVC.Services
{
    // Service class responsible for interacting with the Employee Web API
    public class EmployeeService
    {
        private readonly HttpClient _httpClient;

        // Base URL for the Employee API endpoint
        private readonly string _baseUrl = "http://api-agrienergy-service:8080/api/employee";

        // Constructor with dependency injection for HttpClient
        public EmployeeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Retrieves all employees from the API.
        /// </summary>
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);

                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException($"Request failed with status code: {response.StatusCode}");

                var content = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(content))
                    throw new Exception("Response content is empty.");

                return JsonConvert.DeserializeObject<List<Employee>>(content) ?? new List<Employee>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error getting employees: {ex.Message}");
                return new List<Employee>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing employees: {ex.Message}");
                return new List<Employee>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error getting employees: {ex.Message}");
                return new List<Employee>();
            }
        }

        /// <summary>
        /// Retrieves a specific employee by their ID.
        /// </summary>
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/{id}");
                if (!response.IsSuccessStatusCode) return null;

                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Employee>(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employee {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Sends a request to the API to create a new employee.
        /// </summary>
        public async Task<bool> CreateEmployeeAsync(Employee employee)
        {
            try
            {
                var json = JsonConvert.SerializeObject(employee);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating employee: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sends a request to the API to update an existing employee.
        /// </summary>
        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                var json = JsonConvert.SerializeObject(employee);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_baseUrl}/{employee.EmployeeID}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating employee {employee.EmployeeID}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sends a request to delete an employee by ID from the API.
        /// </summary>
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting employee {id}: {ex.Message}");
                return false;
            }
        }
    }
}
