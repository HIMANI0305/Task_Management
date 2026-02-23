using Microsoft.EntityFrameworkCore;
using TaskManagement.Models.Entities;
using TaskManagement.Repository.Interfaces;
using TaskManagement.Repository.Data;

namespace TaskManagement.Repository.Implementations;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetAllProjectsAsync()
    {
        return await _context.Projects
            .Include(p => p.Tasks)
            .ThenInclude(t => t.Employee)
            .ToListAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _context.Projects
            .Include(p => p.Tasks)
            .ThenInclude(t => t.Employee)
            .FirstOrDefaultAsync(p => p.ProjectID == id);
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project> UpdateProjectAsync(Project project)
    {
        // Use Attach to re-attach the entity if it's already being tracked
        _context.Projects.Attach(project);
        _context.Entry(project).State = EntityState.Modified;
        
        // Only update the fields that should be modifiable
        _context.Entry(project).Property(p => p.ProjectName).IsModified = true;
        _context.Entry(project).Property(p => p.Description).IsModified = true;
        _context.Entry(project).Property(p => p.Status).IsModified = true;
        _context.Entry(project).Property(p => p.StartDate).IsModified = true;
        _context.Entry(project).Property(p => p.EndDate).IsModified = true;
        
        // Don't modify CreatedAt
        _context.Entry(project).Property(p => p.CreatedAt).IsModified = false;
        
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return true;
    }
}
