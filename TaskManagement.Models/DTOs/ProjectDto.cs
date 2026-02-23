namespace TaskManagement.Models.DTOs;

public class ProjectDto
{
    public int ProjectID { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
