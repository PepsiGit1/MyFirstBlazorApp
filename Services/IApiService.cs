using MyFirstBlazorApp.Models;

namespace MyFirstBlazorApp.Services;

public interface IApiService
{
    Task<ApiResponse<List<Product>>> GetProductsAsync();
}