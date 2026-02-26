using JiraDashboard.Data;
using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Services;

public class IssueService
{
    private readonly AppDbContext _db;

    public IssueService(AppDbContext db) => _db = db;

    public async Task<List<Issue>> GetIssuesByProjectAsync(int projectId)
    {
        return await _db.Issues
            .Where(i => i.ProjectId == projectId)
            .Include(i => i.Assignee)
            .Include(i => i.Reporter)
            .Include(i => i.Sprint)
            .Include(i => i.Labels).ThenInclude(il => il.Label)
            .Include(i => i.Comments)
            .OrderBy(i => i.Order)
            .ToListAsync();
    }

    public async Task<List<Issue>> GetIssuesBySprintAsync(int sprintId)
    {
        return await _db.Issues
            .Where(i => i.SprintId == sprintId)
            .Include(i => i.Assignee)
            .Include(i => i.Reporter)
            .Include(i => i.Labels).ThenInclude(il => il.Label)
            .Include(i => i.Comments)
            .OrderBy(i => i.Order)
            .ToListAsync();
    }

    public async Task<List<Issue>> GetBacklogIssuesAsync(int projectId)
    {
        return await _db.Issues
            .Where(i => i.ProjectId == projectId && i.SprintId == null)
            .Include(i => i.Assignee)
            .Include(i => i.Reporter)
            .Include(i => i.Labels).ThenInclude(il => il.Label)
            .Include(i => i.Comments)
            .OrderBy(i => i.Order)
            .ToListAsync();
    }

    public async Task<Issue?> GetIssueByIdAsync(int id)
    {
        return await _db.Issues
            .Include(i => i.Assignee)
            .Include(i => i.Reporter)
            .Include(i => i.Sprint)
            .Include(i => i.Project)
            .Include(i => i.ParentIssue)
            .Include(i => i.SubIssues).ThenInclude(s => s.Assignee)
            .Include(i => i.Labels).ThenInclude(il => il.Label)
            .Include(i => i.Comments).ThenInclude(c => c.Author)
            .Include(i => i.Attachments)
            .Include(i => i.LinkedIssues).ThenInclude(l => l.TargetIssue)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Issue> CreateIssueAsync(Issue issue)
    {
        var maxOrder = await _db.Issues
            .Where(i => i.ProjectId == issue.ProjectId)
            .MaxAsync(i => (int?)i.Order) ?? 0;
        issue.Order = maxOrder + 1;
        issue.CreatedAt = DateTime.UtcNow;
        issue.UpdatedAt = DateTime.UtcNow;
        _db.Issues.Add(issue);
        await _db.SaveChangesAsync();
        return issue;
    }

    public async Task UpdateIssueAsync(Issue issue)
    {
        issue.UpdatedAt = DateTime.UtcNow;
        _db.Issues.Update(issue);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateIssueStatusAsync(int issueId, IssueStatus newStatus)
    {
        var issue = await _db.Issues.FindAsync(issueId);
        if (issue != null)
        {
            issue.Status = newStatus;
            issue.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task MoveIssueToSprintAsync(int issueId, int? sprintId)
    {
        var issue = await _db.Issues.FindAsync(issueId);
        if (issue != null)
        {
            issue.SprintId = sprintId;
            issue.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task DeleteIssueAsync(int id)
    {
        var issue = await _db.Issues.FindAsync(id);
        if (issue != null)
        {
            _db.Issues.Remove(issue);
            await _db.SaveChangesAsync();
        }
    }

    public async Task AddCommentAsync(Comment comment)
    {
        comment.CreatedAt = DateTime.UtcNow;
        comment.UpdatedAt = DateTime.UtcNow;
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
    }

    public async Task<List<Issue>> SearchIssuesAsync(string query, int? projectId = null)
    {
        var q = _db.Issues
            .Include(i => i.Assignee)
            .Include(i => i.Project)
            .AsQueryable();

        if (projectId.HasValue)
            q = q.Where(i => i.ProjectId == projectId.Value);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(i => i.Title.Contains(query) || i.Key.Contains(query) || i.Description.Contains(query));

        return await q.Take(20).ToListAsync();
    }

    public async Task<Dictionary<IssueStatus, List<Issue>>> GetKanbanBoardAsync(int projectId, int? sprintId = null)
    {
        var query = _db.Issues
            .Where(i => i.ProjectId == projectId)
            .Include(i => i.Assignee)
            .Include(i => i.Labels).ThenInclude(il => il.Label)
            .Include(i => i.Comments)
            .AsQueryable();

        if (sprintId.HasValue)
            query = query.Where(i => i.SprintId == sprintId.Value);

        var issues = await query.OrderBy(i => i.Order).ToListAsync();

        return new Dictionary<IssueStatus, List<Issue>>
        {
            [IssueStatus.Todo] = issues.Where(i => i.Status == IssueStatus.Todo).ToList(),
            [IssueStatus.InProgress] = issues.Where(i => i.Status == IssueStatus.InProgress).ToList(),
            [IssueStatus.InReview] = issues.Where(i => i.Status == IssueStatus.InReview).ToList(),
            [IssueStatus.Done] = issues.Where(i => i.Status == IssueStatus.Done).ToList(),
        };
    }
}
