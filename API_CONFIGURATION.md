# API Configuration Summary

## Your API Endpoint
**Base URL:** `http://localhost:4000/api`  
**Products Endpoint:** `http://localhost:4000/api/product/all`

## Configuration Files Updated

### 1. Program.cs
```csharp
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:4000/api");
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

### 2. appsettings.json
```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:4000/api/",
    "TimeoutSeconds": 30
  }
}
```

### 3. Product Model
Located at: `Models/Product.cs`

Properties:
- `Guid Id`
- `string Name`
- `string Description`
- `decimal Price`
- `string Image`
- `DateTime CreatedAt`
- `DateTime UpdatedAt`
- `List<float> Embedding`
- `Guid? CategoryId`
- `string Brand`
- `List<string> Size`
- `int Rating`
- `int RatingCount`

## Available API Methods

### IApiService Interface
```csharp
Task<ApiResponse<List<Product>>> GetUsersAsync();      // Legacy name, gets all products
Task<ApiResponse<List<Product>>> GetProductsAsync();   // Gets all products
Task<ApiResponse<Product>> GetProductByIdAsync(Guid id); // Gets single product
```

## How to Use

### In Home.razor
The Home page is already configured with a "Load Products" button that:
1. Calls the API at `http://localhost:4000/api/product/all`
2. Displays products in a table with:
   - ID (first 8 chars)
   - Name
   - Description (truncated to 50 chars)
   - Price (formatted as currency)
   - Brand
   - Rating with star emoji

### Test Your API
1. Make sure your backend API is running on `http://localhost:4000`
2. Run your Blazor app: `dotnet run`
3. Navigate to the Home page
4. Click "Load Products" button
5. Products should appear in the table

## Troubleshooting

### CORS Issues
If you get CORS errors, make sure your backend API allows requests from your Blazor app:

```csharp
// In your backend API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:5001", "http://localhost:5000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

app.UseCors("AllowBlazor");
```

### Connection Refused
- Verify your backend API is running on port 4000
- Check if the endpoint `/api/product/all` is accessible
- Try accessing `http://localhost:4000/api/product/all` directly in your browser

### No Data Displayed
- Check browser console for errors (F12)
- Check the Network tab to see if the API call was made
- Look at the response from your API

## Next Steps

1. **Add More Endpoints**: Extend `IApiService` with more methods (create, update, delete products)
2. **Error Handling**: Improve error messages and user feedback
3. **Loading States**: The UI already has loading spinners
4. **Pagination**: Add pagination if you have many products
5. **Search/Filter**: Add search and filter functionality
6. **Product Details**: Create a detail page for individual products

## Example: Adding a Detail Page

Create `ProductDetails.razor`:
```razor
@page "/product/{id:guid}"
@inject IApiService ApiService

<h2>Product Details</h2>

@if (product != null)
{
    <div>
        <h3>@product.Name</h3>
        <p>@product.Description</p>
        <p>Price: $@product.Price</p>
        <p>Brand: @product.Brand</p>
        <p>Rating: @product.Rating ⭐</p>
    </div>
}

@code {
    [Parameter]
    public Guid Id { get; set; }
    
    private Product? product;
    
    protected override async Task OnInitializedAsync()
    {
        var response = await ApiService.GetProductByIdAsync(Id);
        if (response.Success)
        {
            product = response.Data;
        }
    }
}
```
