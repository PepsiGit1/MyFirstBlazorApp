using System.Net.Http.Json;
using System.Text.Json;
using MyFirstBlazorApp.Models;

namespace MyFirstBlazorApp.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;

    public ApiService(HttpClient httpClient, ILogger<ApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ApiResponse<List<Product>>> GetProductsAsync()
    {
        try
        {
            var apiResponse = await _httpClient.GetFromJsonAsync<ProductApiResponse>("product/all");
            
            if (apiResponse?.Success == true && apiResponse.Data != null)
            {
                Console.WriteLine($"Successfully loaded {apiResponse.Data.Count} products");
                return new ApiResponse<List<Product>>
                {
                    Success = true,
                    Data = apiResponse.Data,
                    Message = $"Products retrieved successfully (Total: {apiResponse.Count})"
                };
            }
            else
            {
                return new ApiResponse<List<Product>>
                {
                    Success = false,
                    Message = "API returned unsuccessful response"
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching products");
            return new ApiResponse<List<Product>>
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }
}
