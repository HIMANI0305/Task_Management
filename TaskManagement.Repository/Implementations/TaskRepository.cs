using Microsoft.EntityFrameworkCore;
using TaskManagement.Models.Entities;
using TaskManagement.Repository.Interfaces;
using TaskManagement.Repository.Data;

namespace TaskManagement.Repository.Implementations;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Employee)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByEmployeeIdAsync(int empId)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Employee)
            .Where(t => t.EmpID == empId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId)
    {
        return await _context.Tasks
            .Include(t => t.Employee)
            .Where(t => t.ProjectID == projectId)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Employee)
            .FirstOrDefaultAsync(t => t.TaskID == id);
    }

    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        task.Status = "Pending";

        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<TaskItem> UpdateTaskAsync(TaskItem task)
    {
        // First, get the existing task from the database to preserve CreatedAt
        var existingTask = await _context.Tasks.FindAsync(task.TaskID);
        
        if (existingTask == null)
        {
            throw new InvalidOperationException($"Task with ID {task.TaskID} not found.");
        }
        
        // Update only the modifiable fields while preserving CreatedAt
        existingTask.ProjectID = task.ProjectID;
        existingTask.EmpID = task.EmpID;
        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.EstimatedDays = task.EstimatedDays;
        existingTask.StartDate = task.StartDate;
        existingTask.EndDate = task.EndDate;
        existingTask.Status = task.EndDate.HasValue ? "Completed" : "Pending";
        
        await _context.SaveChangesAsync();
        return existingTask;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}
