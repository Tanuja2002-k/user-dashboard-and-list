namespace ZymrDashboardMvc.Models;

public class UserDto
{
    public int id { get; set; }
    public string? createdAt { get; set; }
    public string? avatar { get; set; }
    public string? name { get; set; }
    public string? gender { get; set; }
    public string? location { get; set; }
    public int? age { get; set; }
    public bool? isAdmin { get; set; }
}
