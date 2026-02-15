# API Response Structure Documentation

## Your API Response Format

Your backend API wraps responses in a consistent structure. Here's what we discovered:

### 1. Get All Products: `/api/product/all`

**Response Structure:**
```json
{
  "success": true,
  "offset": 0,
  "limit": 100,
  "count": 70,
  "data": [
    {
      "id": "f8ea38ab-eb54-46ce-a8c9-76fa7c3df67f",
      "name": "Licensed Metal Shoes",
      "description": "Experience the black brilliance...",
      "price": 1986.09,
      "image": "https://loremflickr.com/...",
      "createdAt": "2026-02-15T03:55:18.948Z",
      "updatedAt": "2026-02-15T03:55:18.948Z",
      "embedding": [],
      "categoryId": null,
      "brand": "Langworth Inc",
      "size": ["XXL"],
      "rating": 0,
      "ratingCount": 0
    }
  ]
}
```

**Model Created:** `ProductApiResponse`
- `bool Success` - Indicates if request was successful
- `int Offset` - Pagination offset
- `int Limit` - Pagination limit
- `int Count` - Total number of products
- `List<Product> Data` - Array of product objects

### 2. Get Single Product: `/api/product/{id}`

**Response Structure:**
```json
{
  "success": true,
  "data": {
    "product": {
      "id": "f8ea38ab-...",
      "name": "Licensed Metal Shoes",
      // ... all product fields
    },
    "similarProducts": [
      // ... array of similar products
    ]
  }
}
```

**Models Created:**
- `ProductDetailApiResponse`
  - `bool Success`
  - `ProductDetailData Data`

- `ProductDetailData`
  - `Product Product` - The requested product
  - `List<Product> SimilarProducts` - Related products

## Updated Code

### ApiService.cs
The service now properly deserializes the wrapped API responses:

```csharp
public async Task<ApiResponse<List<Product>>> GetProductsAsync()
{
    var apiResponse = await _httpClient.GetFromJsonAsync<ProductApiResponse>("product/all");
    
    if (apiResponse?.Success == true && apiResponse.Data != null)
    {
        return new ApiResponse<List<Product>>
        {
            Success = true,
            Data = apiResponse.Data,
            Message = $"Products retrieved successfully (Total: {apiResponse.Count})"
        };
    }
    // ... error handling
}
```

## Why This Matters

### The Problem
Initially, we tried to deserialize directly to `List<Product>`, but your API returns:
```json
{
  "success": true,
  "data": [...]  ← Products are nested here
}
```

### The Solution
Create wrapper models that match your API's response structure, then extract the data we need.

## Benefits of This API Structure

✅ **Consistent Error Handling** - The `success` field indicates request status  
✅ **Pagination Support** - Built-in `offset`, `limit`, and `count` fields  
✅ **Flexible** - Can add metadata without changing data structure  
✅ **Related Data** - Single product endpoint includes similar products  

## Testing

Run your Blazor app and click "Load Products". You should now see:
- ✅ No JSON deserialization errors
- ✅ All 70 products loaded
- ✅ Success message shows total count
- ✅ Products display in the table

## Pagination (Future Enhancement)

Your API supports pagination with `offset` and `limit`. You can add this functionality:

```csharp
public async Task<ApiResponse<List<Product>>> GetProductsAsync(int offset = 0, int limit = 100)
{
    var apiResponse = await _httpClient.GetFromJsonAsync<ProductApiResponse>(
        $"product/all?offset={offset}&limit={limit}"
    );
    // ... rest of the code
}
```

Then in your Razor page, add "Load More" or pagination controls.

## Similar Products Feature

The single product endpoint returns similar products. You can use this for a product detail page:

```razor
@page "/product/{id:guid}"
@inject IApiService ApiService

<h2>@product?.Name</h2>
<p>@product?.Description</p>

@if (similarProducts?.Any() == true)
{
    <h3>Similar Products</h3>
    <div class="row">
        @foreach (var similar in similarProducts)
        {
            <div class="col-md-3">
                <div class="card">
                    <h5>@similar.Name</h5>
                    <p>$@similar.Price</p>
                </div>
            </div>
        }
    </div>
}

@code {
    [Parameter]
    public Guid Id { get; set; }
    
    private Product? product;
    private List<Product>? similarProducts;
    
    protected override async Task OnInitializedAsync()
    {
        var response = await ApiService.GetProductByIdAsync(Id);
        if (response.Success)
        {
            product = response.Data;
            // Note: Current implementation doesn't expose similarProducts
            // You'd need to update the service to return both
        }
    }
}
```

## Next Steps

1. ✅ **Test the app** - Products should load without errors
2. 🔄 **Add pagination** - Implement page navigation
3. 🔄 **Create product detail page** - Show individual product with similar items
4. 🔄 **Add search/filter** - Let users find specific products
5. 🔄 **Implement caching** - Cache products to reduce API calls
