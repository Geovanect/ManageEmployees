using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Server.Interface;
using EmployeesManageApp.Server.Repository;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Server.Service;

public class AuthService(IAuthRepository _repository) : IAuthService
{
    public async Task<User?> RegisterAsync(RegisterUserDto userDto)
    {
        var user = await _repository.RegisterAsync(userDto);
        if (user is null)
        {
            throw new Exception("User already exists");
        }
        return user;
    }

    public async Task<TokenResponseDto> LoginAsync(LoginUserDto userDto)
    {
        if (string.IsNullOrEmpty(userDto.Email) || string.IsNullOrEmpty(userDto.Password))
        {
            throw new Exception("Email or Password is empty");
        }

        var response = await _repository.LoginAsync(userDto);
        if (response is null)
        {
            throw new Exception("Invalid credentials");
        }

        return response;
    }

    public async Task<List<User?>> GetUsersAsync()
    {
        var response = await _repository.GetUsersAsync();
        if (response is null)
        {
            throw new Exception("No users found");
        }

        return response;
    }
}