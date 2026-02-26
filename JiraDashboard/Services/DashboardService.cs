using JiraDashboard.Data;
using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Services;

public class DashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var issues = await _db.Issues.ToListAsync();
        var projects = await _db.Projects.Where(p => !p.IsArchived).ToListAsync();
        var activeSprints = await _db.Sprints.Where(s => s.Status == SprintStatus.Active).ToListAsync();

        return new DashboardStats
        {
            TotalProjects = projects.Count,
            TotalIssues = issues.Count,
            OpenIssues = issues.Count(i => i.Status != IssueStatus.Done),
            DoneIssues = issues.Count(i => i.Status == IssueStatus.Done),
            InProgressIssues = issues.Count(i => i.Status == IssueStatus.InProgress),
            InReviewCount = issues.Count(i => i.Status == IssueStatus.InReview),
            TodoCount = issues.Count(i => i.Status == IssueStatus.Todo),
            ActiveSprints = activeSprints.Count,
            HighPriorityIssues = issues.Count(i => (i.Priority == IssuePriority.High || i.Priority == IssuePriority.Highest) && i.Status != IssueStatus.Done),
            BugCount = issues.Count(i => i.Type == IssueType.Bug && i.Status != IssueStatus.Done)
        };
    }

    public async Task<List<Issue>> GetRecentIssuesAsync(int count = 10)
    {
        return await _db.Issues
            .Include(i => i.Project)
            .Include(i => i.Assignee)
            .OrderByDescending(i => i.UpdatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<Issue>> GetMyAssignedIssuesAsync(int userId, int count = 10)
    {
        return await _db.Issues
            .Where(i => i.AssigneeId == userId && i.Status != IssueStatus.Done)
            .Include(i => i.Project)
            .Include(i => i.Sprint)
            .OrderBy(i => i.Priority)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<ActivityItem>> GetRecentActivityAsync(int count = 15)
    {
        var recentIssues = await _db.Issues
            .Include(i => i.Project)
            .Include(i => i.Reporter)
            .OrderByDescending(i => i.CreatedAt)
            .Take(count / 2)
            .ToListAsync();

        var recentComments = await _db.Comments
            .Include(c => c.Issue).ThenInclude(i => i.Project)
            .Include(c => c.Author)
            .OrderByDescending(c => c.CreatedAt)
            .Take(count / 2)
            .ToListAsync();

        var activities = new List<ActivityItem>();

        foreach (var issue in recentIssues)
        {
            activities.Add(new ActivityItem
            {
                Type = "issue_created",
                Title = $"created issue {issue.Key}",
                Description = issue.Title,
                User = issue.Reporter?.Name ?? "Unknown",
                UserInitials = issue.Reporter?.AvatarInitials ?? "?",
                UserColor = issue.Reporter?.AvatarColor ?? "#999",
                ProjectName = issue.Project?.Name ?? "",
                ProjectKey = issue.Project?.Key ?? "",
                IssueId = issue.Id,
                Timestamp = issue.CreatedAt
            });
        }

        foreach (var comment in recentComments)
        {
            activities.Add(new ActivityItem
            {
                Type = "comment_added",
                Title = $"commented on {comment.Issue?.Key}",
                Description = comment.Content.Length > 80 ? comment.Content[..80] + "..." : comment.Content,
                User = comment.Author?.Name ?? "Unknown",
                UserInitials = comment.Author?.AvatarInitials ?? "?",
                UserColor = comment.Author?.AvatarColor ?? "#999",
                ProjectName = comment.Issue?.Project?.Name ?? "",
                ProjectKey = comment.Issue?.Project?.Key ?? "",
                IssueId = comment.IssueId,
                Timestamp = comment.CreatedAt
            });
        }

        return activities.OrderByDescending(a => a.Timestamp).Take(count).ToList();
    }
}

public class DashboardStats
{
    public int TotalProjects { get; set; }
    public int TotalIssues { get; set; }
    public int OpenIssues { get; set; }
    public int DoneIssues { get; set; }
    public int InProgressIssues { get; set; }
    public int InReviewCount { get; set; }
    public int TodoCount { get; set; }
    public int ActiveSprints { get; set; }
    public int HighPriorityIssues { get; set; }
    public int BugCount { get; set; }
}

public class ActivityItem
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string UserInitials { get; set; } = string.Empty;
    public string UserColor { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ProjectKey { get; set; } = string.Empty;
    public int IssueId { get; set; }
    public DateTime Timestamp { get; set; }
}
