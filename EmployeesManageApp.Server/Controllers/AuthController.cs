using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Server.Interface;
using EmployeesManageApp.Server.Service;
using EmployeesManageApp.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesManageApp.Server.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService _service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<User?>> RegisterAsync(RegisterUserDto userDto)
    {
        var response = await _service.RegisterAsync(userDto);
        if (response is null)
        {
            return BadRequest("Cant register user");
        }
        return Ok(response);
    }
    
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseDto>> LoginAsync(LoginUserDto userDto)
    {
        var response = await _service.LoginAsync(userDto);
        if (response is null)
        {
            return BadRequest("Cant Login user");
        }
        return Ok(response);
    }
    
}