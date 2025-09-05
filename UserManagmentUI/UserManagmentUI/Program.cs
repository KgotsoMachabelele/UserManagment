var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Configure API base URL
var apiBase = builder.Configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7102";

// Register HttpClient for ApiClient with the base address
builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.BaseAddress = new Uri(apiBase);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();

public record UserVM(int Id, string FirstName, string LastName, string Email);

public class ApiClient
{
    private readonly HttpClient _http;
    public ApiClient(HttpClient http) { _http = http; }

    public async Task<List<UserVM>> GetUsersAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<UserVM>>("/api/users") ?? new();
        }
        catch
        {
            return new List<UserVM>();
        }
    }

    public async Task<UserVM?> GetUserAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<UserVM>($"/api/users/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CreateUserAsync(UserVM u)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/users", new
            {
                u.FirstName,
                u.LastName,
                u.Email,
                GroupIds = new List<int>()
            });
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(UserVM u)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"/api/users/{u.Id}", new
            {
                u.FirstName,
                u.LastName,
                u.Email,
                GroupIds = new List<int>()
            });
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"/api/users/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}