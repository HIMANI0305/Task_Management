using TaskManagement.Models.Entities;

namespace TaskManagement.Repository.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();
    Task<IEnumerable<TaskItem>> GetTasksByEmployeeIdAsync(int empId);
    Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId);
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> CreateTaskAsync(TaskItem task);
    Task<TaskItem> UpdateTaskAsync(TaskItem task);
    Task<bool> DeleteTaskAsync(int id);
}
