namespace TaskManagement.Models.ViewModels;

public class ProfileVM
{
    public int EmpID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
}

public class UpdateProfileVM
{
    public string Name { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
}
