namespace JiraDashboard.Models;

public class Label
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#0052CC";
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public ICollection<IssueLabel> IssueLabels { get; set; } = new List<IssueLabel>();
}

public class IssueLabel
{
    public int IssueId { get; set; }
    public Issue Issue { get; set; } = null!;
    public int LabelId { get; set; }
    public Label Label { get; set; } = null!;
}

public class IssueAttachment
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public int IssueId { get; set; }
    public Issue Issue { get; set; } = null!;
}

public class IssueLink
{
    public int Id { get; set; }
    public string LinkType { get; set; } = "blocks"; // blocks, is blocked by, relates to, duplicates
    public int SourceIssueId { get; set; }
    public Issue SourceIssue { get; set; } = null!;
    public int TargetIssueId { get; set; }
    public Issue TargetIssue { get; set; } = null!;
}
