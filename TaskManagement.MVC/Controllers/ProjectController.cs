using Microsoft.AspNetCore.Mvc;
using TaskManagement.MVC.Services;

namespace TaskManagement.MVC.Controllers;

public class ProjectController : Controller
{
    private readonly ApiServices _apiServices;

    public ProjectController(ApiServices apiServices)
    {
        _apiServices = apiServices;
    }

    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        var projects = await _apiServices.GetProjectsAsync();
        ViewBag.Role = role;
        return View(projects);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin")
            return Forbid();
            
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(string projectName, string description)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin")
            return Forbid();

        if (string.IsNullOrWhiteSpace(projectName))
        {
            TempData["ProjectError"] = "Project name is required.";
            return View();
        }

        var result = await _apiServices.CreateProjectAsync(new { ProjectName = projectName, Description = description });
        if (result)
        {
            TempData["ProjectSuccess"] = "Project created successfully.";
            return RedirectToAction("Index");
        }
            
        TempData["ProjectError"] = "Failed to create project.";
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin")
            return Forbid();

        await _apiServices.DeleteProjectAsync(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Start(int id)
    {
        await _apiServices.StartProjectAsync(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Complete(int id)
    {
        await _apiServices.CompleteProjectAsync(id);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        var project = await _apiServices.GetProjectAsync(id);
        if (project == null)
            return NotFound();

        ViewBag.Role = role;
        return View(project);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin")
            return Forbid();

        var project = await _apiServices.GetProjectAsync(id);
        if (project == null)
            return NotFound();

        return View(project);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, string projectName, string description)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin")
            return Forbid();

        if (string.IsNullOrWhiteSpace(projectName))
        {
            TempData["ProjectError"] = "Project name is required.";
            return RedirectToAction("Edit", new { id });
        }

        var result = await _apiServices.UpdateProjectAsync(id, new { ProjectName = projectName, Description = description });
        if (result)
        {
            TempData["ProjectSuccess"] = "Project updated successfully.";
        }
        else
        {
            TempData["ProjectError"] = "Failed to update project.";
        }
        return RedirectToAction("Index");
    }
}
