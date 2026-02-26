using JiraDashboard.Data;
using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Services;

public class SprintService
{
    private readonly AppDbContext _db;

    public SprintService(AppDbContext db) => _db = db;

    public async Task<List<Sprint>> GetSprintsByProjectAsync(int projectId)
    {
        return await _db.Sprints
            .Where(s => s.ProjectId == projectId)
            .Include(s => s.Issues).ThenInclude(i => i.Assignee)
            .OrderBy(s => s.Order)
            .ToListAsync();
    }

    public async Task<Sprint?> GetActiveSprintAsync(int projectId)
    {
        return await _db.Sprints
            .Include(s => s.Issues).ThenInclude(i => i.Assignee)
            .FirstOrDefaultAsync(s => s.ProjectId == projectId && s.Status == SprintStatus.Active);
    }

    public async Task<Sprint> CreateSprintAsync(Sprint sprint)
    {
        var maxOrder = await _db.Sprints
            .Where(s => s.ProjectId == sprint.ProjectId)
            .MaxAsync(s => (int?)s.Order) ?? 0;
        sprint.Order = maxOrder + 1;
        sprint.CreatedAt = DateTime.UtcNow;
        _db.Sprints.Add(sprint);
        await _db.SaveChangesAsync();
        return sprint;
    }

    public async Task StartSprintAsync(int sprintId)
    {
        var sprint = await _db.Sprints.FindAsync(sprintId);
        if (sprint != null)
        {
            sprint.Status = SprintStatus.Active;
            sprint.StartDate = DateTime.UtcNow;
            if (!sprint.EndDate.HasValue)
                sprint.EndDate = DateTime.UtcNow.AddDays(14);
            await _db.SaveChangesAsync();
        }
    }

    public async Task CompleteSprintAsync(int sprintId, int? moveToSprintId = null)
    {
        var sprint = await _db.Sprints
            .Include(s => s.Issues)
            .FirstOrDefaultAsync(s => s.Id == sprintId);

        if (sprint != null)
        {
            sprint.Status = SprintStatus.Completed;
            sprint.EndDate = DateTime.UtcNow;

            // Move incomplete issues to next sprint or backlog
            var incompleteIssues = sprint.Issues.Where(i => i.Status != IssueStatus.Done).ToList();
            foreach (var issue in incompleteIssues)
            {
                issue.SprintId = moveToSprintId;
            }

            await _db.SaveChangesAsync();
        }
    }

    public async Task UpdateSprintAsync(Sprint sprint)
    {
        _db.Sprints.Update(sprint);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteSprintAsync(int sprintId)
    {
        var sprint = await _db.Sprints.FindAsync(sprintId);
        if (sprint != null)
        {
            // Move all issues to backlog
            var issues = await _db.Issues.Where(i => i.SprintId == sprintId).ToListAsync();
            foreach (var issue in issues)
                issue.SprintId = null;

            _db.Sprints.Remove(sprint);
            await _db.SaveChangesAsync();
        }
    }
}
