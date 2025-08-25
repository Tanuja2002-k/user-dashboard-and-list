namespace ZymrDashboardMvc.Models;

public class DashboardViewModel
{
    public int TotalUsers { get; set; }
    public string CreatedPerDayLabelsJson { get; set; } = "[]";
    public string CreatedPerDayCountsJson { get; set; } = "[]";
    public string AvatarCountsJson { get; set; } = "[]";
    public string SignupHoursCountsJson { get; set; } = "[]";
    public List<UserDto> RecentUsers { get; set; } = new();
}
