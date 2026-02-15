namespace MyFirstBlazorApp.Models;

public class ProductApiResponse
{
    public bool Success { get; set; }
    public int Offset { get; set; }
    public int Limit { get; set; }
    public int Count { get; set; }
    public List<Product>? Data { get; set; }
}
