# API Integration Structure

## Overview
This Blazor application has a complete API integration structure with service layer, models, and dependency injection.

## Project Structure

```
MyFirstBlazorApp/
├── Models/                     # Data models
│   ├── ApiResponse.cs         # Generic API response wrapper
│   ├── User.cs                # User model
│   └── Post.cs                # Post model
├── Services/                  # Service layer
│   ├── IApiService.cs         # Service interface
│   └── ApiService.cs          # Service implementation
├── Configuration/             # Configuration classes
│   └── ApiSettings.cs         # API settings model
└── Components/Pages/          # Razor pages
    └── Home.razor             # Example page using API
```

## Features

### 1. Models
- **ApiResponse<T>**: Generic wrapper for API responses with success status and message
- **User**: User data model
- **Post**: Post data model

### 2. Services
The `ApiService` implements `IApiService` and provides:
- `GetUsersAsync()`: Fetch all users
- `GetUserByIdAsync(int id)`: Fetch a single user
- `GetPostsAsync()`: Fetch all posts
- `GetPostByIdAsync(int id)`: Fetch a single post
- `CreatePostAsync(Post post)`: Create a new post
- `UpdatePostAsync(int id, Post post)`: Update an existing post
- `DeletePostAsync(int id)`: Delete a post

### 3. Dependency Injection
Configured in `Program.cs` with HttpClient factory pattern:
```csharp
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

### 4. Configuration
API settings can be configured in `appsettings.json`:
```json
{
  "ApiSettings": {
    "BaseUrl": "https://jsonplaceholder.typicode.com/",
    "TimeoutSeconds": 30
  }
}
```

## Usage Example

### In a Razor Component:
```razor
@page "/example"
@using MyFirstBlazorApp.Services
@using MyFirstBlazorApp.Models
@inject IApiService ApiService

<button @onclick="LoadData">Load Data</button>

@code {
    private List<User>? users;
    
    private async Task LoadData()
    {
        var response = await ApiService.GetUsersAsync();
        if (response.Success)
        {
            users = response.Data;
        }
    }
}
```

## Changing the API Endpoint

### Option 1: Update appsettings.json
Change the `BaseUrl` in `appsettings.json` to your API endpoint.

### Option 2: Update Program.cs
Modify the HttpClient configuration in `Program.cs`:
```csharp
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("https://your-api.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

## Adding Authentication

To add authentication (e.g., Bearer token), modify the HttpClient configuration:

```csharp
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri("https://your-api.com/");
    client.DefaultRequestHeaders.Authorization = 
        new AuthenticationHeaderValue("Bearer", "your-token");
});
```

## Error Handling

All API methods return `ApiResponse<T>` with:
- `Success`: Boolean indicating if the request succeeded
- `Message`: Error or success message
- `Data`: The actual data (null if error)

Always check the `Success` property before using the data:
```csharp
var response = await ApiService.GetUsersAsync();
if (response.Success)
{
    // Use response.Data
}
else
{
    // Handle error: response.Message
}
```

## Testing the Application

1. Run the application:
   ```bash
   dotnet run
   ```

2. Navigate to the Home page
3. Click "Load Users" or "Load Posts" buttons
4. Data will be fetched from the JSONPlaceholder API (a free fake API for testing)

## Next Steps

1. **Add Your Own Models**: Create models matching your API's data structure
2. **Extend the Service**: Add methods for your specific API endpoints
3. **Add Authentication**: Implement authentication if your API requires it
4. **Error Handling UI**: Create better error handling and user notifications
5. **Loading States**: Enhance loading indicators and user feedback
6. **Caching**: Implement caching strategies for frequently accessed data
