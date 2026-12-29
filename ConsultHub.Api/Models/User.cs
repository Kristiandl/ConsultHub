namespace ConsultHub.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<TimeEntry> TimeEntries { get; set; } = new();
    public UserRole Role { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
}