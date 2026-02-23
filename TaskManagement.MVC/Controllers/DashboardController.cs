using Microsoft.AspNetCore.Mvc;
using TaskManagement.MVC.Services;

namespace TaskManagement.MVC.Controllers;

public class DashboardController : Controller
{
    private readonly ApiServices _apiServices;

    public DashboardController(ApiServices apiServices)
    {
        _apiServices = apiServices;
    }

    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        ViewBag.Name = HttpContext.Session.GetString("Name");
        ViewBag.Role = role;

        var tasks = await _apiServices.GetTasksAsync();
        ViewBag.Tasks = tasks;

        if (role == "Admin")
        {
            var employees = await _apiServices.GetEmployeesAsync();
            var projects = await _apiServices.GetProjectsAsync();
            ViewBag.Employees = employees;
            ViewBag.Projects = projects;
        }

        return View();
    }
}
