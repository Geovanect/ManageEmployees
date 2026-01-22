
using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Server.Interface;
using EmployeesManageApp.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesManageApp.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IAuthService _service) : ControllerBase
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
    public async Task<ActionResult<string?>> LoginAsyync(LoginUserDto userDto)
    {
        var response = await _service.LoginAsync(userDto);
        if (response is null)
        {
            return BadRequest("Cant Login user");
        }
        return Ok("Login sucess");
    }

    [HttpGet("getUsers")]
    public async Task<ActionResult<List<User>>> GetUsersAsync()
    {
        var response = await _service.GetUsersAsync();
        if (response is null)
        {
            return BadRequest("No users found");
        }
        return Ok(response);
    }
    
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("controller funcionando");
    }
}