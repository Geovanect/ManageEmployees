using System.Net.Http.Json;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Client.Services;

public class AuthService(HttpClient _client)
{
    public async Task<bool> RegisterAsync(RegisterUserDto userDto)
    {
        var response = await _client.PostAsJsonAsync("api/User/register", userDto);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error registering user");
        }
        return response.IsSuccessStatusCode;
    }
    public async Task<bool> LoginAsync(LoginUserDto userDto)
    {
        var response = await _client.PostAsJsonAsync("api/User/login", userDto);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error logging user");
        }

        return response.IsSuccessStatusCode;
    }
}