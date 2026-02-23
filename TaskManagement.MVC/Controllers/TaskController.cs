using Microsoft.AspNetCore.Mvc;
using TaskManagement.MVC.Services;
using System.Text.Json;

namespace TaskManagement.MVC.Controllers;

public class TaskController : Controller
{
    private readonly ApiServices _apiServices;

    public TaskController(ApiServices apiServices)
    {
        _apiServices = apiServices;
    }

    public async Task<IActionResult> Index()
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        var tasks = await _apiServices.GetTasksAsync();
        var projects = await _apiServices.GetProjectsAsync();
        
        ViewBag.Tasks = tasks;
        ViewBag.Projects = projects;
        ViewBag.Role = role;
        
        // Get employees for Admin to assign tasks
        if (role == "Admin")
        {
            var employees = await _apiServices.GetEmployeesAsync();
            ViewBag.Employees = employees;
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(string title, string description, int estimatedDays, int projectId, int? empId)
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        if (string.IsNullOrWhiteSpace(title) || estimatedDays <= 0 || projectId <= 0)
        {
            TempData["TaskError"] = "Please enter valid task details.";
            return RedirectToAction("Index");
        }

        var currentEmpId = HttpContext.Session.GetInt32("EmpID") ?? 0;
        if (currentEmpId <= 0)
            return RedirectToAction("Login", "Account");

        if (role == "Admin" && (!empId.HasValue || empId.Value <= 0))
        {
            TempData["TaskError"] = "Please select an employee to assign the task.";
            return RedirectToAction("Index");
        }
        
        // If Admin and empId is provided, use that; otherwise use current user
        var assignedEmpId = (role == "Admin" && empId.HasValue && empId.Value > 0) ? empId.Value : currentEmpId;
        
        var task = new 
        {
            Title = title,
            Description = description,
            EstimatedDays = estimatedDays,
            ProjectID = projectId,
            EmpID = assignedEmpId,
            Status = "Pending"
        };

        var created = await _apiServices.CreateTaskAsync(task);
        if (!created)
        {
            TempData["TaskError"] = "Failed to create task.";
            return RedirectToAction("Index");
        }

        TempData["TaskSuccess"] = "Task created successfully.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, string title, string description, int estimatedDays, DateTime? startDate, DateTime? endDate)
    {
        var taskResult = await _apiServices.GetTaskAsync(id);
        if (!taskResult.HasValue)
            return NotFound();

        var taskJson = taskResult.Value;

        var task = new 
        {
            Title = title,
            Description = description,
            EstimatedDays = estimatedDays,
            ProjectID = taskJson.GetProperty("projectID").GetInt32(),
            EmpID = taskJson.GetProperty("empID").GetInt32(),
            StartDate = startDate,
            EndDate = endDate
        };

        await _apiServices.UpdateTaskAsync(id, task);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Start(int id)
    {
        var taskResult = await _apiServices.GetTaskAsync(id);
        if (taskResult.HasValue)
        {
            var task = taskResult.Value;
            var startDate = DateTime.UtcNow;
            var title = task.GetProperty("title").GetString();
            var description = task.GetProperty("description").GetString();
            var estimatedDays = task.GetProperty("estimatedDays").GetInt32();
            var projectId = task.GetProperty("projectID").GetInt32();
            var empId = task.GetProperty("empID").GetInt32();
            DateTime? endDate = TryGetNullableDateTime(task, "endDate");

            var updateTask = new 
            {
                Title = title,
                Description = description,
                EstimatedDays = estimatedDays,
                ProjectID = projectId,
                EmpID = empId,
                StartDate = startDate,
                EndDate = endDate
            };

            await _apiServices.UpdateTaskAsync(id, updateTask);
        }
        
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Complete(int id)
    {
        var taskResult = await _apiServices.GetTaskAsync(id);
        if (taskResult.HasValue)
        {
            var task = taskResult.Value;
            var endDate = DateTime.UtcNow;
            var title = task.GetProperty("title").GetString();
            var description = task.GetProperty("description").GetString();
            var estimatedDays = task.GetProperty("estimatedDays").GetInt32();
            var projectId = task.GetProperty("projectID").GetInt32();
            var empId = task.GetProperty("empID").GetInt32();
            var startDate = TryGetNullableDateTime(task, "startDate") ?? endDate;

            var updateTask = new 
            {
                Title = title,
                Description = description,
                EstimatedDays = estimatedDays,
                ProjectID = projectId,
                EmpID = empId,
                StartDate = startDate,
                EndDate = endDate
            };

            await _apiServices.UpdateTaskAsync(id, updateTask);
        }
        
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _apiServices.DeleteTaskAsync(id);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Accuracy(int id)
    {
        var task = await _apiServices.GetTaskAsync(id);
        if (!task.HasValue)
            return NotFound();

        var accuracy = await _apiServices.GetTaskAccuracyAsync(id);
        ViewBag.Accuracy = accuracy;
        ViewBag.Task = task;
        return View(task.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        var task = await _apiServices.GetTaskAsync(id);
        if (!task.HasValue)
            return NotFound();

        var projects = await _apiServices.GetProjectsAsync();
        ViewBag.Projects = projects;
        ViewBag.Role = role;
        
        if (role == "Admin")
        {
            var employees = await _apiServices.GetEmployeesAsync();
            ViewBag.Employees = employees;
        }

        return View(task.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, string title, string description, int estimatedDays, int projectId, int? empId, DateTime? startDate, DateTime? endDate)
    {
        var role = HttpContext.Session.GetString("Role");
        if (string.IsNullOrEmpty(role))
            return RedirectToAction("Login", "Account");

        if (string.IsNullOrWhiteSpace(title) || estimatedDays <= 0 || projectId <= 0)
        {
            TempData["TaskError"] = "Please enter valid task details.";
            return RedirectToAction("Edit", new { id });
        }

        if (startDate.HasValue && endDate.HasValue && endDate < startDate)
        {
            TempData["TaskError"] = "End Date cannot be earlier than Start Date.";
            return RedirectToAction("Edit", new { id });
        }

        var currentEmpId = HttpContext.Session.GetInt32("EmpID") ?? 0;
        
        // If Admin and empId is provided, use that; otherwise use current user
        var assignedEmpId = (role == "Admin" && empId.HasValue && empId.Value > 0) ? empId.Value : currentEmpId;

        var task = new 
        {
            Title = title,
            Description = description,
            EstimatedDays = estimatedDays,
            ProjectID = projectId,
            EmpID = assignedEmpId,
            StartDate = startDate,
            EndDate = endDate
        };

        var updated = await _apiServices.UpdateTaskAsync(id, task);
        if (!updated)
        {
            TempData["TaskError"] = "Failed to update task.";
            return RedirectToAction("Edit", new { id });
        }

        TempData["TaskSuccess"] = "Task updated successfully.";
        return RedirectToAction("Index");
    }

    private static DateTime? TryGetNullableDateTime(JsonElement source, string propertyName)
    {
        if (!source.TryGetProperty(propertyName, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.String && value.TryGetDateTime(out var dateTime))
        {
            return dateTime;
        }

        return null;
    }
}
