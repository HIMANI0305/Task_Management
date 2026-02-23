namespace TaskManagement.Models.DTOs;

public class TaskItemDto
{
    public int TaskID { get; set; }
    public int ProjectID { get; set; }
    public int EmpID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EstimatedDays { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Pending";
    
    // For display purposes
    public string? ProjectName { get; set; }
    public string? EmployeeName { get; set; }
    
    // For accuracy calculation
    public int? ActualDays => StartDate.HasValue && EndDate.HasValue 
        ? (int)(EndDate.Value - StartDate.Value).TotalDays 
        : null;
}
