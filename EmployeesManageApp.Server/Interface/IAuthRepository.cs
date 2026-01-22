
using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Server.Interface;

public interface IAuthRepository
{
    Task<User?> RegisterAsync(RegisterUserDto userDto);
    Task<TokenResponseDto?> LoginAsync(LoginUserDto userDto);
    Task<List<User?>> GetUsersAsync();

}