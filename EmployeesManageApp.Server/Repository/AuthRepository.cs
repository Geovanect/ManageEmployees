using EmployeesManageApp.Server.Data;
using EmployeesManageApp.Server.Entities;
using EmployeesManageApp.Server.Interface;
using EmployeesManageApp.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmployeesManageApp.Server.Repository;

public class AuthRepository(EmployeesManageDbContext _context, ITokenJwt _repository) : IAuthRepository
{
    public async Task<User?> RegisterAsync(RegisterUserDto userDto) 
    {
        var user = new User();
        if (await _context.Users.FirstOrDefaultAsync(u => u.Email == userDto.Email) != null)
        {
            return null;
        }
        user.Name = userDto.Name;
        user.LastName = userDto.LastName;
        user.Email = userDto.Email;
        user.Password = new PasswordHasher<User>()
            .HashPassword(user, userDto.Password);
        user.Role = userDto.Role;
        
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<TokenResponseDto> LoginAsync(LoginUserDto userDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u =>u.Email == userDto.Email );
        if (user is null)
        {
            return null;
        }
        if (new PasswordHasher<User>().VerifyHashedPassword(user, user.Password, userDto.Password) ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        return await _repository.CreateTokenResponseAsync(user);
    }

    public async Task<List<User?>> GetUsersAsync()
    {
        var response = await _context.Users.ToListAsync();
        if (response is null)
        {
            return null;
        }
        return response; 
    }
}