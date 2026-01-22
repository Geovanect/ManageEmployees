using System.ComponentModel.DataAnnotations;

namespace EmployeesManageApp.Shared.Dtos;

public class RegisterUserDto
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? LastName { get; set; }
    [Required]
    public string? Email { get; set; }
    [Required]
    public string? Password { get; set; }
    public string? Role { get; set; }
}