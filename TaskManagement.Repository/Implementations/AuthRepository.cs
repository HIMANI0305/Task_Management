using Microsoft.EntityFrameworkCore;
using TaskManagement.Models.Entities;
using TaskManagement.Repository.Data;
using TaskManagement.Repository.Interfaces;

namespace TaskManagement.Repository.Implementations;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> RegisterAsync(string email, string password, string role)
    {
        var employee = new Employee
        {
            Email = email,
            Password = password,
            Role = role,
            Name = email.Split('@')[0],
            CreatedAt = DateTime.Now
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee?> LoginAsync(string email, string password)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == email);
        if (employee == null || employee.Password != password)
        {
            return null;
        }

        return employee;
    }

    public async Task<Employee?> GetEmployeeByEmailAsync(string email)
    {
        return await _context.Employees.FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<bool> ChangePasswordAsync(int empId, string currentPassword, string newPassword)
    {
        var employee = await _context.Employees.FindAsync(empId);
        if (employee == null || employee.Password != currentPassword)
        {
            return false;
        }

        employee.Password = newPassword;
        await _context.SaveChangesAsync();
        return true;
    }
}
