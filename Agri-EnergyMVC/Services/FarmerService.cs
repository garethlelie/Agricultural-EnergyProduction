using System.Text;
using Agri_EnergyMVC.Models;
using Newtonsoft.Json;

namespace Agri_EnergyMVC.Services
{
    // Service class to interact with the Farmer Web API for CRUD operations
    public class FarmerService
    {
        private readonly HttpClient _httpClient;

        // Base URL of the Farmer API endpoint
        private readonly string _baseUrl = "http://api-agrienergy-service:8080/api/farmer";

        // Constructor that accepts an HttpClient via dependency injection
        public FarmerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Retrieves all farmers from the API.
        /// </summary>
        public async Task<List<Farmer>> GetAllFarmersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Request failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    throw new Exception("Response content is empty.");
                }

                return JsonConvert.DeserializeObject<List<Farmer>>(content) ?? new List<Farmer>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error getting farmers: {ex.Message}");
                return new List<Farmer>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing farmers: {ex.Message}");
                return new List<Farmer>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error getting farmers: {ex.Message}");
                return new List<Farmer>();
            }
        }

        /// <summary>
        /// Retrieves a single farmer by ID from the API.
        /// </summary>
        public async Task<Farmer?> GetFarmerByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/{id}");
                if (!response.IsSuccessStatusCode) return null;

                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Farmer>(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting farmer {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Sends a request to create a new farmer using the API.
        /// </summary>
        public async Task<bool> CreateFarmerAsync(Farmer farmer)
        {
            try
            {
                var json = JsonConvert.SerializeObject(farmer);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl, content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating farmer: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sends a request to update an existing farmer's data.
        /// </summary>
        public async Task<bool> UpdateFarmerAsync(Farmer farmer)
        {
            try
            {
                var json = JsonConvert.SerializeObject(farmer);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_baseUrl}/{farmer.FarmerID}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating farmer {farmer.FarmerID}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sends a request to delete a farmer by ID.
        /// </summary>
        public async Task<bool> DeleteFarmerAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting farmer {id}: {ex.Message}");
                return false;
            }
        }
    }
}
