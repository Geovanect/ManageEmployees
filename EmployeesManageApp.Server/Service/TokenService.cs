using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Server.Interface;
using EmployeesManageApp.Shared.Dtos;

namespace EmployeesManageApp.Server.Service;

public class TokenService(ITokenJwt _token) : ITokenService
{
    public string CreateTokenAsync(User user)
    {
        return _token.CreateToken(user);
    }
    
    public string GenerateRefreshToken()
    {
        return  _token.CreateRefreshToken();
    }

    public async Task<string> GenerateRefreshTokenAndSaveAsync(User user)
    {
        return await _token.CreateRefreshTokenAndSaveAsync(user);
    }
    public async Task<TokenResponseDto> CreateTokenResponseAsync(User user)
    {
        return await _token.CreateTokenResponseAsync(user);
    }
    
    
}

