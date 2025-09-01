// MVC: ProductService.cs
using System.Text;
using Agri_EnergyMVC.Models;
using Newtonsoft.Json;

namespace Agri_EnergyMVC.Services
{
    // Service responsible for managing product-related API calls between the MVC frontend and the Web API
    public class ProductService
    {
        private readonly HttpClient _httpClient;

        // Base URL for the Product API
        private readonly string _baseUrl = "http://api-agrienergy-service:8080/api/product";

        // Constructor that injects HttpClient via dependency injection
        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Retrieves a list of all products from the API.
        /// </summary>
        public async Task<List<Product>> GetAllProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"API returned non-success status code: {response.StatusCode}");
                    throw new HttpRequestException($"Request failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(content))
                {
                    Console.WriteLine("API returned empty content");
                    throw new Exception("Response content is empty.");
                }

                var products = JsonConvert.DeserializeObject<List<Product>>(content);
                Console.WriteLine($"Successfully retrieved {products?.Count ?? 0} products from API");
                return products ?? new List<Product>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP error getting products: {ex.Message}");
                return new List<Product>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON deserialization error getting products: {ex.Message}");
                return new List<Product>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error getting products: {ex.Message}");
                return new List<Product>();
            }
        }

        /// <summary>
        /// Retrieves a specific product by ID from the API.
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                Console.WriteLine($"Requesting product with ID: {id}");
                var response = await _httpClient.GetAsync($"{_baseUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"API returned non-success status code: {response.StatusCode}");
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                var product = JsonConvert.DeserializeObject<Product>(content);
                Console.WriteLine($"Successfully retrieved product: {product?.ProductName}");
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting product {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Retrieves all products and filters them by a specific FarmerID.
        /// </summary>
        public async Task<List<Product>> GetProductsByFarmerIdAsync(int farmerId)
        {
            try
            {
                Console.WriteLine($"Getting products for farmer ID: {farmerId}");
                var allProducts = await GetAllProductsAsync();
                var filteredProducts = allProducts.Where(p => p.FarmerID == farmerId).ToList();
                Console.WriteLine($"Found {filteredProducts.Count} products for farmer ID: {farmerId}");
                return filteredProducts;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting products for farmer {farmerId}: {ex.Message}");
                return new List<Product>();
            }
        }

        /// <summary>
        /// Sends a request to create a new product via the API.
        /// </summary>
        public async Task<bool> CreateProductAsync(Product product)
        {
            try
            {
                // Prevent serialization of the Farmer navigation property to avoid circular references
                product.Farmer = null;

                var json = JsonConvert.SerializeObject(product);
                Console.WriteLine($"Sending product data to API: {json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_baseUrl, content);

                Console.WriteLine($"API Response Status Code: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error Response: {errorContent}");
                    return false;
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Success Response: {responseContent}");
                Console.WriteLine("Product created successfully");
                return true;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"HTTP error creating product: {ex.Message}");
                return false;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON serialization error creating product: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error creating product: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }

        /// <summary>
        /// Sends a request to update an existing product.
        /// </summary>
        public async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                // Prevent circular references
                product.Farmer = null;

                var json = JsonConvert.SerializeObject(product);
                Console.WriteLine($"Sending update for product ID {product.ProductID}: {json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"{_baseUrl}/{product.ProductID}", content);

                Console.WriteLine($"API Response Status Code: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error Response: {errorContent}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating product {product.ProductID}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sends a request to delete a product by ID.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                Console.WriteLine($"Sending delete request for product ID: {id}");
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");

                Console.WriteLine($"API Response Status Code: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error Response: {errorContent}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting product {id}: {ex.Message}");
                return false;
            }
        }
    }
}