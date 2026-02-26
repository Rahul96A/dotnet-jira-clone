using JiraDashboard.Data;
using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Services;

public class ProjectService
{
    private readonly AppDbContext _db;

    public ProjectService(AppDbContext db) => _db = db;

    public async Task<List<Project>> GetAllProjectsAsync()
    {
        return await _db.Projects
            .Where(p => !p.IsArchived)
            .Include(p => p.Members).ThenInclude(m => m.User)
            .Include(p => p.Issues)
            .Include(p => p.Sprints)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Project?> GetProjectByIdAsync(int id)
    {
        return await _db.Projects
            .Include(p => p.Members).ThenInclude(m => m.User)
            .Include(p => p.Issues)
            .Include(p => p.Sprints)
            .Include(p => p.Labels)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        project.CreatedAt = DateTime.UtcNow;
        project.UpdatedAt = DateTime.UtcNow;
        if (string.IsNullOrWhiteSpace(project.AvatarInitials))
            project.AvatarInitials = project.Key;
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
        return project;
    }

    public async Task UpdateProjectAsync(Project project)
    {
        project.UpdatedAt = DateTime.UtcNow;
        _db.Projects.Update(project);
        await _db.SaveChangesAsync();
    }

    public async Task ArchiveProjectAsync(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project != null)
        {
            project.IsArchived = true;
            project.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<ProjectStats> GetProjectStatsAsync(int projectId)
    {
        var issues = await _db.Issues.Where(i => i.ProjectId == projectId).ToListAsync();
        var activeSprint = await _db.Sprints.FirstOrDefaultAsync(s => s.ProjectId == projectId && s.Status == SprintStatus.Active);

        return new ProjectStats
        {
            TotalIssues = issues.Count,
            TodoCount = issues.Count(i => i.Status == IssueStatus.Todo),
            InProgressCount = issues.Count(i => i.Status == IssueStatus.InProgress),
            InReviewCount = issues.Count(i => i.Status == IssueStatus.InReview),
            DoneCount = issues.Count(i => i.Status == IssueStatus.Done),
            BugCount = issues.Count(i => i.Type == IssueType.Bug),
            StoryCount = issues.Count(i => i.Type == IssueType.Story),
            TaskCount = issues.Count(i => i.Type == IssueType.Task),
            ActiveSprintName = activeSprint?.Name,
            BacklogCount = issues.Count(i => i.SprintId == null)
        };
    }
}

public class ProjectStats
{
    public int TotalIssues { get; set; }
    public int TodoCount { get; set; }
    public int InProgressCount { get; set; }
    public int InReviewCount { get; set; }
    public int DoneCount { get; set; }
    public int BugCount { get; set; }
    public int StoryCount { get; set; }
    public int TaskCount { get; set; }
    public string? ActiveSprintName { get; set; }
    public int BacklogCount { get; set; }

    public double CompletionPercentage => TotalIssues > 0 ? (double)DoneCount / TotalIssues * 100 : 0;
}
