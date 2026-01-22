using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Server.Interface;

public interface ITokenService
{
    string CreateTokenAsync(User user);
    string GenerateRefreshToken();
    Task<string> GenerateRefreshTokenAndSaveAsync(User user);
    Task<TokenResponseDto> CreateTokenResponseAsync(User user);
}