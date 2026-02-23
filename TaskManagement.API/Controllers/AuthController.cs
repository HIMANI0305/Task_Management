using Microsoft.AspNetCore.Mvc;
using TaskManagement.Models.DTOs;
using TaskManagement.Repository.Interfaces;
using TaskManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepository;
    private readonly JwtService _jwtService;

    public AuthController(IAuthRepository authRepository, JwtService jwtService)
    {
        _authRepository = authRepository;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var employee = await _authRepository.LoginAsync(loginDto.Email, loginDto.Password);
        
        if (employee == null)
            return Unauthorized(new { message = "Invalid credentials" });

        var token = _jwtService.GenerateToken(employee.EmpID, employee.Email, employee.Role, employee.Name);

        return Ok(new 
        { 
            token,
            employee = new 
            {
                employee.EmpID,
                employee.Name,
                employee.Email,
                employee.Role,
                employee.ProfileImage
            }
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginDto registerDto)
    {
        var existingEmployee = await _authRepository.GetEmployeeByEmailAsync(registerDto.Email);
        if (existingEmployee != null)
            return BadRequest(new { message = "Email already exists" });

        var employee = await _authRepository.RegisterAsync(registerDto.Email, registerDto.Password, "Employee");
        
        if (employee == null)
            return BadRequest(new { message = "Registration failed" });

        var token = _jwtService.GenerateToken(employee.EmpID, employee.Email, employee.Role, employee.Name);

        return Ok(new { token, employee = new { employee.EmpID, employee.Name, employee.Email, employee.Role } });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var currentUserId = int.TryParse(userIdClaim, out var parsedId) ? parsedId : 0;

        if (currentUserId == 0)
            return Unauthorized(new { message = "Invalid user context" });

        // Employees can only change their own password. Admin can change any.
        if (role != "Admin" && changePasswordDto.EmpID != currentUserId)
            return Forbid();

        var result = await _authRepository.ChangePasswordAsync(
            changePasswordDto.EmpID,
            changePasswordDto.OldPassword,
            changePasswordDto.NewPassword);
        
        if (!result)
            return BadRequest(new { message = "Failed to change password" });

        return Ok(new { message = "Password changed successfully" });
    }
}
