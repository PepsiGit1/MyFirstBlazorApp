# API Testing Guide

## The Problem (Now Fixed!)
You were getting a **404 Not Found** error because of incorrect URL path handling.

### What Was Wrong:
- **Base URL**: `http://localhost:4000/api` (no trailing slash)
- **Endpoint**: `/product/all` (leading slash)
- **Result**: `http://localhost:4000/product/all` ❌ (the `/api` was being removed!)

### What's Fixed:
- **Base URL**: `http://localhost:4000/api/` (WITH trailing slash)
- **Endpoint**: `product/all` (NO leading slash)
- **Result**: `http://localhost:4000/api/product/all` ✅

## Quick Test Steps

### 1. Test Your Backend API First
Open a terminal and test if your API is running:

```bash
curl http://localhost:4000/api/product/all
```

**Expected:** You should see JSON data with your products.

**If this fails:**
- Make sure your backend API is running on port 4000
- Check if the endpoint is `/api/product/all` or just `/product/all`
- Verify the route in your backend code

### 2. Test from Browser
Open your browser and navigate to:
```
http://localhost:4000/api/product/all
```

You should see your product data in JSON format.

### 3. Run Your Blazor App
```bash
dotnet run
```

Navigate to the Home page and click "Load Products".

## If You Still Get 404 Error

### Check 1: Verify Your Backend Route
In your backend API, the route should be something like:
```csharp
[HttpGet("product/all")]  // or [Route("api/product/all")]
public async Task<IActionResult> GetAllProducts()
{
    // your code
}
```

### Check 2: Different Port?
If your API runs on a different port, update `Program.cs`:
```csharp
client.BaseAddress = new Uri("http://localhost:YOUR_PORT/api/");
```

### Check 3: Different Route Structure?
If your API uses a different structure like:
- `http://localhost:4000/products` → Use `"http://localhost:4000/"` and `"products"`
- `http://localhost:4000/api/v1/product/all` → Use `"http://localhost:4000/api/v1/"` and `"product/all"`

## Common API Route Patterns

### Pattern 1: With /api prefix
```
Backend: http://localhost:4000/api/product/all
Program.cs: new Uri("http://localhost:4000/api/")
ApiService: "product/all"
```

### Pattern 2: Without /api prefix
```
Backend: http://localhost:4000/product/all
Program.cs: new Uri("http://localhost:4000/")
ApiService: "product/all"
```

### Pattern 3: With version
```
Backend: http://localhost:4000/api/v1/product/all
Program.cs: new Uri("http://localhost:4000/api/v1/")
ApiService: "product/all"
```

## Testing with Postman or curl

### GET All Products
```bash
curl -X GET http://localhost:4000/api/product/all
```

### GET Single Product (if you have an ID)
```bash
curl -X GET http://localhost:4000/api/product/YOUR-GUID-HERE
```

## Debug Tips

### Enable Detailed Logging
Add this to your `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "System.Net.Http.HttpClient": "Debug"
    }
  }
}
```

This will show you the exact URL being called in the console.

### Add Debug Output
The `ApiService` already logs errors. Check your console output for:
```
Successfully loaded X products
```
or
```
Failed to load products: Error message
```

## CORS Issues (If You Get CORS Errors)

If your backend API needs CORS configuration:

```csharp
// In your backend API Program.cs or Startup.cs
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://localhost:5001", "http://localhost:5000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// After app is built
app.UseCors();
```

## Success Indicators

✅ **In Browser Console (F12):**
- No red errors
- Network tab shows 200 status for the API call

✅ **In Blazor Console:**
- "Successfully loaded X products" message

✅ **On the Page:**
- Table displays with product data
- No error messages

## Still Having Issues?

1. **Stop and restart your Blazor app** after making changes
2. **Clear browser cache** (Ctrl+Shift+Delete or Cmd+Shift+Delete)
3. **Check both apps are running**: Backend on 4000, Blazor on 5000/5001
4. **Verify the exact URL** your backend expects using API documentation or backend code
