using TaskManagement.Models.DTOs;
using TaskManagement.Models.Entities;

namespace TaskManagement.Repository.Interfaces;

public interface IAuthRepository
{
    Task<Employee?> RegisterAsync(string email, string password, string role);
    Task<Employee?> LoginAsync(string email, string password);
    Task<Employee?> GetEmployeeByEmailAsync(string email);
    Task<bool> ChangePasswordAsync(int empId, string currentPassword, string newPassword);
}
