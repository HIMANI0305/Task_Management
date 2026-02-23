using Microsoft.AspNetCore.Mvc;
using TaskManagement.MVC.Services;

namespace TaskManagement.MVC.Controllers;

public class ProfileController : Controller
{
    private readonly ApiServices _apiServices;

    public ProfileController(ApiServices apiServices)
    {
        _apiServices = apiServices;
    }

    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        return role == "Admin"
            ? RedirectToAction(nameof(AdminProfile))
            : RedirectToAction(nameof(EmployeeProfile));
    }

    [HttpGet]
    public async Task<IActionResult> AdminProfile()
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");
        if (role != "Admin")
            return RedirectToAction(nameof(EmployeeProfile));

        var employee = await _apiServices.GetCurrentEmployeeAsync();
        var stats = await _apiServices.GetAdminStatsAsync();
        
        ViewBag.Employee = employee;
        ViewBag.Stats = stats;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> EmployeeProfile()
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");
        if (role == "Admin")
            return RedirectToAction(nameof(AdminProfile));

        var employee = await _apiServices.GetCurrentEmployeeAsync();
        var stats = await _apiServices.GetEmployeeStatsAsync();
        
        ViewBag.Employee = employee;
        ViewBag.Stats = stats;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Update(string name, string profileImage)
    {
        var empId = HttpContext.Session.GetInt32("EmpID");
        if (empId == null)
            return RedirectToAction("Login", "Account");

        var result = await _apiServices.UpdateEmployeeAsync(empId.Value, new { Name = name, ProfileImage = profileImage });
        
        if (result)
        {
            HttpContext.Session.SetString("Name", name);
            TempData["ProfileSuccess"] = "Profile updated successfully.";
            var role = HttpContext.Session.GetString("Role");
            return role == "Admin" ? RedirectToAction(nameof(AdminProfile)) : RedirectToAction(nameof(EmployeeProfile));
        }
        
        TempData["ProfileError"] = "Failed to update profile.";
        var currentRole = HttpContext.Session.GetString("Role");
        return currentRole == "Admin" ? RedirectToAction(nameof(AdminProfile)) : RedirectToAction(nameof(EmployeeProfile));
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
    {
        var empId = HttpContext.Session.GetInt32("EmpID");
        if (empId == null)
            return RedirectToAction("Login", "Account");

        var result = await _apiServices.ChangePasswordAsync(empId.Value, oldPassword, newPassword);
        
        if (result)
        {
            ViewBag.Message = "Password changed successfully";
            return View();
        }
        
        ModelState.AddModelError("", "Failed to change password");
        return View();
    }
}
