namespace JiraDashboard.Models;

public class Issue
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueType Type { get; set; } = IssueType.Task;
    public IssuePriority Priority { get; set; } = IssuePriority.Medium;
    public IssueStatus Status { get; set; } = IssueStatus.Todo;
    public int? StoryPoints { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int Order { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public int? SprintId { get; set; }
    public Sprint? Sprint { get; set; }

    public int? AssigneeId { get; set; }
    public AppUser? Assignee { get; set; }

    public int ReporterId { get; set; }
    public AppUser Reporter { get; set; } = null!;

    public int? ParentIssueId { get; set; }
    public Issue? ParentIssue { get; set; }
    public ICollection<Issue> SubIssues { get; set; } = new List<Issue>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<IssueLabel> Labels { get; set; } = new List<IssueLabel>();
    public ICollection<IssueAttachment> Attachments { get; set; } = new List<IssueAttachment>();
    public ICollection<IssueLink> LinkedIssues { get; set; } = new List<IssueLink>();
    public ICollection<IssueLink> LinkedByIssues { get; set; } = new List<IssueLink>();
}

public enum IssueType
{
    Epic,
    Story,
    Bug,
    Task,
    SubTask
}

public enum IssuePriority
{
    Lowest,
    Low,
    Medium,
    High,
    Highest
}

public enum IssueStatus
{
    Todo,
    InProgress,
    InReview,
    Done
}
