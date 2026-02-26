using JiraDashboard.Data;
using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Services;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) => _db = db;

    public async Task<List<AppUser>> GetAllUsersAsync()
    {
        return await _db.Users.OrderBy(u => u.Name).ToListAsync();
    }

    public async Task<AppUser?> GetUserByIdAsync(int id)
    {
        return await _db.Users
            .Include(u => u.AssignedIssues)
            .Include(u => u.ReportedIssues)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<AppUser>> GetProjectMembersAsync(int projectId)
    {
        return await _db.ProjectMembers
            .Where(pm => pm.ProjectId == projectId)
            .Select(pm => pm.User)
            .OrderBy(u => u.Name)
            .ToListAsync();
    }

    // Simulate current user (first user for demo)
    public async Task<AppUser?> GetCurrentUserAsync()
    {
        return await _db.Users.FirstOrDefaultAsync();
    }
}
