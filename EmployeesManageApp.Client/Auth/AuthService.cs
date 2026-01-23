using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Client.Services;
public class AuthService(HttpClient _client, ILocalStorageService _localStorage, AuthStateProvider _authStateProvider)
{
    public async Task<bool> RegisterAsync(RegisterUserDto userDto)
    {
        var response = await _client.PostAsJsonAsync("api/Auth/register", userDto);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error registering user");
        }
        return response.IsSuccessStatusCode;
    }
    public async Task<TokenResponseDto> LoginAsync(LoginUserDto userDto)
    {
        var response = await _client.PostAsJsonAsync("api/Auth/login", userDto);
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error logging user");
        }
        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponseDto>();

        if (tokenResponse is null)
        {
            return null;
        }

        await _localStorage.SetItemAsync("AccessToken", tokenResponse.AccessToken);
        await _localStorage.SetItemAsync("RefreshToken", tokenResponse.RefreshToken);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokenResponse.AccessToken);
        
        _authStateProvider.NotifyAuthentication(tokenResponse.AccessToken);
        
        return tokenResponse;
    }
}