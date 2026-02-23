using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Repository.Interfaces;
using System.Security.Claims;
using TaskManagement.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly AppDbContext _context;

    public EmployeeController(IEmployeeRepository employeeRepository, AppDbContext context)
    {
        _employeeRepository = employeeRepository;
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    private string GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllEmployees()
    {
        var employees = await _employeeRepository.GetAllEmployeesAsync();
        return Ok(employees.Select(e => new 
        {
            e.EmpID,
            e.Name,
            e.Email,
            e.Role,
            e.ProfileImage,
            e.CreatedAt
        }));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var currentUserId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        // Only admin can view other employees
        if (role != "Admin" && id != currentUserId)
            return Forbid();

        var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        return Ok(new 
        {
            employee.EmpID,
            employee.Name,
            employee.Email,
            employee.Role,
            employee.ProfileImage,
            employee.CreatedAt
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentEmployee()
    {
        var userId = GetCurrentUserId();
        var employee = await _employeeRepository.GetEmployeeByIdAsync(userId);
        
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        return Ok(new 
        {
            employee.EmpID,
            employee.Name,
            employee.Email,
            employee.Role,
            employee.ProfileImage,
            employee.CreatedAt
        });
    }

    [HttpGet("me/stats")]
    public async Task<IActionResult> GetCurrentEmployeeStats()
    {
        var userId = GetCurrentUserId();
        var employee = await _employeeRepository.GetEmployeeByIdAsync(userId);
        
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        var tasks = await _context.Tasks
            .Where(t => t.EmpID == userId)
            .ToListAsync();

        var stats = new
        {
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(t => t.Status == "Completed"),
            InProgressTasks = tasks.Count(t => t.Status == "InProgress"),
            PendingTasks = tasks.Count(t => t.Status == "Pending")
        };

        return Ok(stats);
    }

    [HttpGet("admin/stats")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAdminStats()
    {
        var totalEmployees = await _context.Employees.CountAsync();
        var totalProjects = await _context.Projects.CountAsync();
        var totalTasks = await _context.Tasks.CountAsync();
        var completedTasks = await _context.Tasks.CountAsync(t => t.Status == "Completed");
        var pendingTasks = await _context.Tasks.CountAsync(t => t.Status == "Pending");
        var inProgressTasks = await _context.Tasks.CountAsync(t => t.Status == "InProgress");

        var stats = new
        {
            TotalEmployees = totalEmployees,
            TotalProjects = totalProjects,
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            PendingTasks = pendingTasks,
            InProgressTasks = inProgressTasks
        };

        return Ok(stats);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto updateDto)
    {
        var currentUserId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        // Only the employee themselves or admin can update profile
        if (role != "Admin" && id != currentUserId)
            return Forbid();

        var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
        if (employee == null)
            return NotFound(new { message = "Employee not found" });

        // Update allowed fields
        if (!string.IsNullOrEmpty(updateDto.Name))
            employee.Name = updateDto.Name;
        
        if (!string.IsNullOrEmpty(updateDto.ProfileImage))
            employee.ProfileImage = updateDto.ProfileImage;

        var updatedEmployee = await _employeeRepository.UpdateEmployeeAsync(employee);
        
        return Ok(new 
        {
            updatedEmployee.EmpID,
            updatedEmployee.Name,
            updatedEmployee.Email,
            updatedEmployee.Role,
            updatedEmployee.ProfileImage
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var result = await _employeeRepository.DeleteEmployeeAsync(id);
        if (!result)
            return NotFound(new { message = "Employee not found" });

        return Ok(new { message = "Employee deleted successfully" });
    }
}

public class UpdateEmployeeDto
{
    public string Name { get; set; } = string.Empty;
    public string ProfileImage { get; set; } = string.Empty;
}
