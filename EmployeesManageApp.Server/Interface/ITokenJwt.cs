using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Server.Interface;

public interface ITokenJwt
{
    string CreateToken(User user);
    string CreateRefreshToken();
    Task<string> CreateRefreshTokenAndSaveAsync(User user);
    Task<TokenResponseDto> CreateTokenResponseAsync(User user);
}