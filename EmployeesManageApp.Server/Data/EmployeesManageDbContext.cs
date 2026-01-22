using EmployeesManageApp.Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeesManageApp.Server.Data;

public class EmployeesManageDbContext : DbContext
{
    public EmployeesManageDbContext(DbContextOptions<EmployeesManageDbContext> options) : base(options)
    { }
    
    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
    
}