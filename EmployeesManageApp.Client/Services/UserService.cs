namespace EmployeesManageApp.Client.Services;

public class UserService(HttpClient _client)
{
    public async Task<bool> GetUserAsync()
    {
        var response = await _client.GetAsync("api/User/getUsers");
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Error getting users");
        }
        return response.IsSuccessStatusCode;
    }
}