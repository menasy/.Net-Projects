using train_app.Clients;
using train_app.Models.DTOs;

namespace train_app.Clients;

public class UserClient : IUserClient
{
    private readonly HttpClient _httpClient;

    public UserClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        var baseUrl = Environment.GetEnvironmentVariable("BaseUrl") ?? "https://jsonplaceholder.typicode.com";
        _httpClient.BaseAddress = new Uri(baseUrl);
    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        var response = await _httpClient.GetAsync("/users");
        response.EnsureSuccessStatusCode();
        var users = await response.Content.ReadFromJsonAsync<List<UserDto>>();
        return users ?? new List<UserDto>();
    }


}