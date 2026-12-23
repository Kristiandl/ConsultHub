namespace ConsultHub.Api.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public List<TimeEntry> TimeEntries { get; set; } = new();
}