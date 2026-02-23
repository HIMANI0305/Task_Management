using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Models.DTOs;
using TaskManagement.Repository.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;

    public ProjectController(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProjects()
    {
        var projects = await _projectRepository.GetAllProjectsAsync();
        var projectDtos = projects.Select(p => MapToDto(p));
        return Ok(projectDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(int id)
    {
        var project = await _projectRepository.GetProjectByIdAsync(id);
        if (project == null)
            return NotFound(new { message = "Project not found" });

        return Ok(MapToDto(project));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateProject([FromBody] ProjectDto projectDto)
    {
        if (string.IsNullOrWhiteSpace(projectDto.ProjectName))
            return BadRequest(new { message = "Project name is required" });

        var project = new TaskManagement.Models.Entities.Project
        {
            ProjectName = projectDto.ProjectName.Trim(),
            Description = projectDto.Description,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        var createdProject = await _projectRepository.CreateProjectAsync(project);
        return CreatedAtAction(nameof(GetProject), new { id = createdProject.ProjectID }, MapToDto(createdProject));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] ProjectDto projectDto)
    {
        if (string.IsNullOrWhiteSpace(projectDto.ProjectName))
            return BadRequest(new { message = "Project name is required" });

        var existingProject = await _projectRepository.GetProjectByIdAsync(id);
        if (existingProject == null)
            return NotFound(new { message = "Project not found" });

        existingProject.ProjectName = projectDto.ProjectName.Trim();
        existingProject.Description = projectDto.Description;

        var updatedProject = await _projectRepository.UpdateProjectAsync(existingProject);
        return Ok(MapToDto(updatedProject));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var result = await _projectRepository.DeleteProjectAsync(id);
        if (!result)
            return NotFound(new { message = "Project not found" });

        return Ok(new { message = "Project deleted successfully" });
    }

    [HttpPost("start/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> StartProject(int id)
    {
        var project = await _projectRepository.GetProjectByIdAsync(id);
        if (project == null)
            return NotFound(new { message = "Project not found" });

        if (project.Status == "Completed")
            return BadRequest(new { message = "Completed project cannot be started again" });

        project.Status = "InProgress";
        project.StartDate ??= DateTime.UtcNow;
        project.EndDate = null;

        var updatedProject = await _projectRepository.UpdateProjectAsync(project);
        return Ok(MapToDto(updatedProject));
    }

    [HttpPost("complete/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CompleteProject(int id)
    {
        var project = await _projectRepository.GetProjectByIdAsync(id);
        if (project == null)
            return NotFound(new { message = "Project not found" });

        if (project.Status == "Completed")
            return BadRequest(new { message = "Project already completed" });

        project.StartDate ??= DateTime.UtcNow;
        project.Status = "Completed";
        project.EndDate = DateTime.UtcNow;

        var updatedProject = await _projectRepository.UpdateProjectAsync(project);
        return Ok(MapToDto(updatedProject));
    }

    private static ProjectDto MapToDto(TaskManagement.Models.Entities.Project project)
    {
        return new ProjectDto
        {
            ProjectID = project.ProjectID,
            ProjectName = project.ProjectName,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            Status = project.Status,
            StartDate = project.StartDate,
            EndDate = project.EndDate
        };
    }
}
