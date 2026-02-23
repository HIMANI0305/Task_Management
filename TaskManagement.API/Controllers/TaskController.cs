using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Models.DTOs;
using TaskManagement.Repository.Interfaces;
using System.Security.Claims;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public TaskController(ITaskRepository taskRepository, IEmployeeRepository employeeRepository)
    {
        _taskRepository = taskRepository;
        _employeeRepository = employeeRepository;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
            return 0;

        return int.Parse(userIdClaim);
    }

    private string GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTasks()
    {
        var role = GetCurrentUserRole();
        var userId = GetCurrentUserId();

        IEnumerable<TaskItemDto> tasks;

        if (role == "Admin")
        {
            var allTasks = await _taskRepository.GetAllTasksAsync();
            tasks = allTasks.Select(t => MapToDto(t));
        }
        else
        {
            var userTasks = await _taskRepository.GetTasksByEmployeeIdAsync(userId);
            tasks = userTasks.Select(t => MapToDto(t));
        }

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound(new { message = "Task not found" });

        var role = GetCurrentUserRole();
        var userId = GetCurrentUserId();

        if (role != "Admin" && task.EmpID != userId)
            return Forbid();

        return Ok(MapToDto(task));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] TaskItemDto taskDto)
    {
        if (taskDto == null)
            return BadRequest(new { message = "Invalid task data" });

        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        int assignedEmpId = role == "Admin" && taskDto.EmpID > 0 
            ? taskDto.EmpID 
            : userId;

        var task = new TaskManagement.Models.Entities.TaskItem
        {
            ProjectID = taskDto.ProjectID,
            EmpID = assignedEmpId,
            Title = taskDto.Title,
            Description = taskDto.Description,
            EstimatedDays = taskDto.EstimatedDays,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        var createdTask = await _taskRepository.CreateTaskAsync(task);

        return CreatedAtAction(
            nameof(GetTask),
            new { id = createdTask.TaskID },
            MapToDto(createdTask)
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] TaskItemDto taskDto)
    {
        if (taskDto == null)
            return BadRequest(new { message = "Invalid task data" });

        var existingTask = await _taskRepository.GetTaskByIdAsync(id);
        if (existingTask == null)
            return NotFound(new { message = "Task not found" });

        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        if (role != "Admin" && existingTask.EmpID != userId)
            return Forbid();

        if (taskDto.StartDate.HasValue && taskDto.EndDate.HasValue &&
            taskDto.EndDate < taskDto.StartDate)
        {
            return BadRequest(new { message = "End date cannot be earlier than start date" });
        }

        existingTask.Title = taskDto.Title;
        existingTask.Description = taskDto.Description;
        existingTask.EstimatedDays = taskDto.EstimatedDays;
        existingTask.StartDate = taskDto.StartDate;
        existingTask.EndDate = taskDto.EndDate;

        if (taskDto.ProjectID > 0)
            existingTask.ProjectID = taskDto.ProjectID;

        if (role == "Admin" && taskDto.EmpID > 0)
            existingTask.EmpID = taskDto.EmpID;

        existingTask.Status = existingTask.EndDate.HasValue
            ? "Completed"
            : "Pending";

        var updatedTask = await _taskRepository.UpdateTaskAsync(existingTask);

        return Ok(MapToDto(updatedTask));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound(new { message = "Task not found" });

        var role = GetCurrentUserRole();
        var userId = GetCurrentUserId();

        if (role != "Admin" && task.EmpID != userId)
            return Forbid();

        var result = await _taskRepository.DeleteTaskAsync(id);

        if (!result)
            return NotFound(new { message = "Task not found" });

        return Ok(new { message = "Task deleted successfully" });
    }

    [HttpGet("accuracy/{id}")]
    public async Task<IActionResult> GetTaskAccuracy(int id)
    {
        var task = await _taskRepository.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound(new { message = "Task not found" });

        var role = GetCurrentUserRole();
        var userId = GetCurrentUserId();

        if (role != "Admin" && task.EmpID != userId)
            return Forbid();

        if (!task.StartDate.HasValue || !task.EndDate.HasValue)
            return Ok(new { message = "Task not completed yet", accuracy = (double?)null });

        var actualDays = CalculateActualDays(task.StartDate.Value, task.EndDate.Value);
        var estimatedDays = task.EstimatedDays;
        var accuracy = ((double)estimatedDays / actualDays) * 100;

        return Ok(new
        {
            estimatedDays,
            actualDays,
            varianceDays = actualDays - estimatedDays,
            accuracy = Math.Round(accuracy, 2)
        });
    }

    private static int CalculateActualDays(DateTime startDate, DateTime endDate)
    {
        var days = (endDate.Date - startDate.Date).Days + 1;
        return Math.Max(days, 1);
    }

    private static TaskItemDto MapToDto(TaskManagement.Models.Entities.TaskItem task)
    {
        return new TaskItemDto
        {
            TaskID = task.TaskID,
            ProjectID = task.ProjectID,
            EmpID = task.EmpID,
            Title = task.Title,
            Description = task.Description,
            EstimatedDays = task.EstimatedDays,
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            Status = task.Status,
            ProjectName = task.Project?.ProjectName,
            EmployeeName = task.Employee?.Name
        };
    }
}