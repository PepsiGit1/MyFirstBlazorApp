namespace MyFirstBlazorApp.Models;

public class Product
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? Image { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public List<float>? Embedding { get; set; }

    public Guid? CategoryId { get; set; }

    public string? Brand { get; set; }

    public List<string>? Size { get; set; }

    public int Rating { get; set; }

    public int RatingCount { get; set; }
}
