namespace JiraDashboard.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AvatarInitials { get; set; } = string.Empty;
    public string AvatarColor { get; set; } = "#0052CC";
    public string Role { get; set; } = "Developer";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Issue> AssignedIssues { get; set; } = new List<Issue>();
    public ICollection<Issue> ReportedIssues { get; set; } = new List<Issue>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<ProjectMember> ProjectMemberships { get; set; } = new List<ProjectMember>();
}
