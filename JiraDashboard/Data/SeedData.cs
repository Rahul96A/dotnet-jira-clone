using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Users.AnyAsync()) return;

        // Users
        var users = new List<AppUser>
        {
            new() { Name = "Alice Johnson", Email = "alice@company.com", AvatarInitials = "AJ", AvatarColor = "#0052CC", Role = "Product Manager" },
            new() { Name = "Bob Smith", Email = "bob@company.com", AvatarInitials = "BS", AvatarColor = "#36B37E", Role = "Senior Developer" },
            new() { Name = "Carol White", Email = "carol@company.com", AvatarInitials = "CW", AvatarColor = "#FF5630", Role = "Frontend Developer" },
            new() { Name = "David Lee", Email = "david@company.com", AvatarInitials = "DL", AvatarColor = "#FF991F", Role = "Backend Developer" },
            new() { Name = "Emma Davis", Email = "emma@company.com", AvatarInitials = "ED", AvatarColor = "#6554C0", Role = "QA Engineer" },
        };
        context.Users.AddRange(users);
        await context.SaveChangesAsync();

        // Projects
        var proj1 = new Project
        {
            Name = "Website Redesign",
            Key = "WR",
            Description = "Complete redesign of the corporate website with modern UI/UX",
            Type = "Scrum",
            Category = "Software",
            AvatarColor = "#0052CC",
            AvatarInitials = "WR"
        };
        var proj2 = new Project
        {
            Name = "Mobile App",
            Key = "MA",
            Description = "Cross-platform mobile application for iOS and Android",
            Type = "Scrum",
            Category = "Software",
            AvatarColor = "#36B37E",
            AvatarInitials = "MA"
        };
        var proj3 = new Project
        {
            Name = "API Platform",
            Key = "AP",
            Description = "RESTful API platform for third-party integrations",
            Type = "Kanban",
            Category = "Software",
            AvatarColor = "#FF5630",
            AvatarInitials = "AP"
        };
        context.Projects.AddRange(proj1, proj2, proj3);
        await context.SaveChangesAsync();

        // Project Members
        var members = new List<ProjectMember>
        {
            new() { ProjectId = proj1.Id, UserId = users[0].Id, Role = "Admin" },
            new() { ProjectId = proj1.Id, UserId = users[1].Id, Role = "Member" },
            new() { ProjectId = proj1.Id, UserId = users[2].Id, Role = "Member" },
            new() { ProjectId = proj1.Id, UserId = users[4].Id, Role = "Member" },
            new() { ProjectId = proj2.Id, UserId = users[0].Id, Role = "Admin" },
            new() { ProjectId = proj2.Id, UserId = users[1].Id, Role = "Member" },
            new() { ProjectId = proj2.Id, UserId = users[3].Id, Role = "Member" },
            new() { ProjectId = proj3.Id, UserId = users[1].Id, Role = "Admin" },
            new() { ProjectId = proj3.Id, UserId = users[3].Id, Role = "Member" },
        };
        context.ProjectMembers.AddRange(members);
        await context.SaveChangesAsync();

        // Labels
        var labels = new List<Label>
        {
            new() { Name = "frontend", Color = "#0052CC", ProjectId = proj1.Id },
            new() { Name = "backend", Color = "#36B37E", ProjectId = proj1.Id },
            new() { Name = "bug", Color = "#FF5630", ProjectId = proj1.Id },
            new() { Name = "enhancement", Color = "#FF991F", ProjectId = proj1.Id },
            new() { Name = "documentation", Color = "#6554C0", ProjectId = proj1.Id },
            new() { Name = "mobile", Color = "#0052CC", ProjectId = proj2.Id },
            new() { Name = "ios", Color = "#36B37E", ProjectId = proj2.Id },
            new() { Name = "android", Color = "#FF5630", ProjectId = proj2.Id },
            new() { Name = "api", Color = "#FF991F", ProjectId = proj3.Id },
            new() { Name = "security", Color = "#FF5630", ProjectId = proj3.Id },
        };
        context.Labels.AddRange(labels);
        await context.SaveChangesAsync();

        // Sprints for Project 1
        var sprint1 = new Sprint
        {
            Name = "Sprint 1",
            Goal = "Set up project foundation and core components",
            Status = SprintStatus.Completed,
            StartDate = DateTime.UtcNow.AddDays(-28),
            EndDate = DateTime.UtcNow.AddDays(-14),
            ProjectId = proj1.Id,
            Order = 1
        };
        var sprint2 = new Sprint
        {
            Name = "Sprint 2",
            Goal = "Implement main user-facing features",
            Status = SprintStatus.Active,
            StartDate = DateTime.UtcNow.AddDays(-7),
            EndDate = DateTime.UtcNow.AddDays(7),
            ProjectId = proj1.Id,
            Order = 2
        };
        var sprint3 = new Sprint
        {
            Name = "Sprint 3",
            Goal = "Testing, performance optimization, and launch prep",
            Status = SprintStatus.Planned,
            ProjectId = proj1.Id,
            Order = 3
        };
        // Sprints for Project 2
        var sprint4 = new Sprint
        {
            Name = "Sprint 1",
            Goal = "App architecture and authentication",
            Status = SprintStatus.Active,
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddDays(9),
            ProjectId = proj2.Id,
            Order = 1
        };
        context.Sprints.AddRange(sprint1, sprint2, sprint3, sprint4);
        await context.SaveChangesAsync();

        // Issues for Project 1 - Sprint 2 (Active)
        var issues = new List<Issue>
        {
            // Epic
            new() { Key = "WR-1", Title = "Homepage Redesign", Description = "Redesign the entire homepage with new design system", Type = IssueType.Epic, Priority = IssuePriority.High, Status = IssueStatus.InProgress, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[2].Id, ReporterId = users[0].Id, StoryPoints = 21, Order = 1 },
            // Stories
            new() { Key = "WR-2", Title = "Implement new navigation menu", Description = "Create a responsive navigation menu with dropdown support", Type = IssueType.Story, Priority = IssuePriority.High, Status = IssueStatus.InProgress, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[2].Id, ReporterId = users[0].Id, StoryPoints = 5, Order = 2 },
            new() { Key = "WR-3", Title = "Hero section with CTA buttons", Description = "Design and implement the hero section with call-to-action buttons", Type = IssueType.Story, Priority = IssuePriority.High, Status = IssueStatus.Todo, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[2].Id, ReporterId = users[0].Id, StoryPoints = 3, Order = 3 },
            new() { Key = "WR-4", Title = "Footer redesign", Description = "Redesign footer with links and social icons", Type = IssueType.Story, Priority = IssuePriority.Medium, Status = IssueStatus.Todo, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[2].Id, ReporterId = users[1].Id, StoryPoints = 2, Order = 4 },
            // Tasks
            new() { Key = "WR-5", Title = "Set up CI/CD pipeline", Description = "Configure GitHub Actions for automated testing and deployment", Type = IssueType.Task, Priority = IssuePriority.Medium, Status = IssueStatus.Done, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[1].Id, ReporterId = users[0].Id, StoryPoints = 3, Order = 5 },
            new() { Key = "WR-6", Title = "Database schema migrations", Description = "Run pending database migrations for new features", Type = IssueType.Task, Priority = IssuePriority.High, Status = IssueStatus.InReview, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[1].Id, ReporterId = users[0].Id, StoryPoints = 2, Order = 6 },
            new() { Key = "WR-7", Title = "Performance audit", Description = "Run Lighthouse audit and fix performance issues", Type = IssueType.Task, Priority = IssuePriority.Medium, Status = IssueStatus.Todo, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[4].Id, ReporterId = users[0].Id, StoryPoints = 5, Order = 7 },
            // Bugs
            new() { Key = "WR-8", Title = "Login form validation broken on mobile", Description = "Form validation messages not showing correctly on iOS Safari", Type = IssueType.Bug, Priority = IssuePriority.High, Status = IssueStatus.InProgress, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[2].Id, ReporterId = users[4].Id, StoryPoints = 2, Order = 8 },
            new() { Key = "WR-9", Title = "404 page shows wrong content", Description = "The 404 error page is displaying outdated content", Type = IssueType.Bug, Priority = IssuePriority.Low, Status = IssueStatus.Todo, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[1].Id, ReporterId = users[4].Id, StoryPoints = 1, Order = 9 },
            new() { Key = "WR-10", Title = "CSS animation causing layout shift", Description = "CLS score impacted by CSS animation on scroll", Type = IssueType.Bug, Priority = IssuePriority.Medium, Status = IssueStatus.InReview, ProjectId = proj1.Id, SprintId = sprint2.Id, AssigneeId = users[2].Id, ReporterId = users[4].Id, StoryPoints = 2, Order = 10 },
            // Backlog items (no sprint)
            new() { Key = "WR-11", Title = "Add dark mode support", Description = "Implement dark/light mode toggle with system preference detection", Type = IssueType.Story, Priority = IssuePriority.Low, Status = IssueStatus.Todo, ProjectId = proj1.Id, AssigneeId = null, ReporterId = users[0].Id, StoryPoints = 8, Order = 11 },
            new() { Key = "WR-12", Title = "Accessibility audit and fixes", Description = "WCAG 2.1 AA compliance audit and remediation", Type = IssueType.Task, Priority = IssuePriority.Medium, Status = IssueStatus.Todo, ProjectId = proj1.Id, AssigneeId = null, ReporterId = users[0].Id, StoryPoints = 5, Order = 12 },
            new() { Key = "WR-13", Title = "SEO optimization", Description = "Meta tags, structured data, and sitemap improvements", Type = IssueType.Task, Priority = IssuePriority.Medium, Status = IssueStatus.Todo, ProjectId = proj1.Id, AssigneeId = null, ReporterId = users[1].Id, StoryPoints = 3, Order = 13 },
            // Project 2 - Mobile App
            new() { Key = "MA-1", Title = "User Authentication Flow", Description = "Implement login/register with OAuth2 support", Type = IssueType.Story, Priority = IssuePriority.Highest, Status = IssueStatus.InProgress, ProjectId = proj2.Id, SprintId = sprint4.Id, AssigneeId = users[3].Id, ReporterId = users[0].Id, StoryPoints = 8, Order = 1 },
            new() { Key = "MA-2", Title = "Push Notification Service", Description = "Implement FCM and APNs for cross-platform push notifications", Type = IssueType.Story, Priority = IssuePriority.High, Status = IssueStatus.Todo, ProjectId = proj2.Id, SprintId = sprint4.Id, AssigneeId = users[1].Id, ReporterId = users[0].Id, StoryPoints = 5, Order = 2 },
            new() { Key = "MA-3", Title = "App crashes on Android 12", Description = "NullPointerException when opening settings on Android 12", Type = IssueType.Bug, Priority = IssuePriority.Highest, Status = IssueStatus.InProgress, ProjectId = proj2.Id, SprintId = sprint4.Id, AssigneeId = users[3].Id, ReporterId = users[4].Id, StoryPoints = 3, Order = 3 },
            new() { Key = "MA-4", Title = "Offline mode support", Description = "Add SQLite caching for offline functionality", Type = IssueType.Story, Priority = IssuePriority.Medium, Status = IssueStatus.Todo, ProjectId = proj2.Id, SprintId = sprint4.Id, AssigneeId = null, ReporterId = users[0].Id, StoryPoints = 13, Order = 4 },
            new() { Key = "MA-5", Title = "Biometric authentication", Description = "Fingerprint and FaceID login support", Type = IssueType.Task, Priority = IssuePriority.Medium, Status = IssueStatus.Done, ProjectId = proj2.Id, SprintId = sprint4.Id, AssigneeId = users[3].Id, ReporterId = users[0].Id, StoryPoints = 5, Order = 5 },
            // Project 3 - API Platform (Kanban)
            new() { Key = "AP-1", Title = "Rate limiting middleware", Description = "Implement per-client rate limiting with Redis", Type = IssueType.Task, Priority = IssuePriority.High, Status = IssueStatus.InProgress, ProjectId = proj3.Id, AssigneeId = users[3].Id, ReporterId = users[1].Id, StoryPoints = 5, Order = 1 },
            new() { Key = "AP-2", Title = "OAuth2 token refresh endpoint", Description = "Add /oauth/refresh endpoint for token renewal", Type = IssueType.Task, Priority = IssuePriority.High, Status = IssueStatus.Todo, ProjectId = proj3.Id, AssigneeId = users[3].Id, ReporterId = users[1].Id, StoryPoints = 3, Order = 2 },
            new() { Key = "AP-3", Title = "API documentation with Swagger", Description = "Comprehensive Swagger/OpenAPI documentation", Type = IssueType.Task, Priority = IssuePriority.Medium, Status = IssueStatus.Done, ProjectId = proj3.Id, AssigneeId = users[1].Id, ReporterId = users[1].Id, StoryPoints = 3, Order = 3 },
            new() { Key = "AP-4", Title = "Webhook delivery system", Description = "Reliable webhook delivery with retry mechanism", Type = IssueType.Story, Priority = IssuePriority.High, Status = IssueStatus.Todo, ProjectId = proj3.Id, AssigneeId = null, ReporterId = users[1].Id, StoryPoints = 8, Order = 4 },
            new() { Key = "AP-5", Title = "Security vulnerability in JWT validation", Description = "JWT algorithm confusion attack vector needs patching", Type = IssueType.Bug, Priority = IssuePriority.Highest, Status = IssueStatus.InReview, ProjectId = proj3.Id, AssigneeId = users[3].Id, ReporterId = users[1].Id, StoryPoints = 2, Order = 5 },
        };
        context.Issues.AddRange(issues);
        await context.SaveChangesAsync();

        // Comments
        var comments = new List<Comment>
        {
            new() { Content = "Working on the navigation structure. Will have a PR by EOD.", IssueId = issues[1].Id, AuthorId = users[2].Id, CreatedAt = DateTime.UtcNow.AddHours(-5) },
            new() { Content = "Please make sure to test on mobile viewports too.", IssueId = issues[1].Id, AuthorId = users[0].Id, CreatedAt = DateTime.UtcNow.AddHours(-3) },
            new() { Content = "This is reproduced on iPhone 13 and iPhone 14. The validation error message disappears immediately.", IssueId = issues[7].Id, AuthorId = users[4].Id, CreatedAt = DateTime.UtcNow.AddHours(-8) },
            new() { Content = "I can take a look at this. Might be related to the event handling update we did last week.", IssueId = issues[7].Id, AuthorId = users[2].Id, CreatedAt = DateTime.UtcNow.AddHours(-4) },
            new() { Content = "CI/CD is set up and all green. Deploying to staging is now automated on merge to main.", IssueId = issues[4].Id, AuthorId = users[1].Id, CreatedAt = DateTime.UtcNow.AddHours(-12) },
            new() { Content = "This is a critical security fix. Escalating priority.", IssueId = issues[20].Id, AuthorId = users[1].Id, CreatedAt = DateTime.UtcNow.AddHours(-2) },
        };
        context.Comments.AddRange(comments);
        await context.SaveChangesAsync();

        // Issue Labels
        var issueLabels = new List<IssueLabel>
        {
            new() { IssueId = issues[1].Id, LabelId = labels[0].Id },
            new() { IssueId = issues[2].Id, LabelId = labels[0].Id },
            new() { IssueId = issues[4].Id, LabelId = labels[1].Id },
            new() { IssueId = issues[7].Id, LabelId = labels[2].Id },
            new() { IssueId = issues[7].Id, LabelId = labels[0].Id },
            new() { IssueId = issues[20].Id, LabelId = labels[9].Id },
        };
        context.IssueLabels.AddRange(issueLabels);
        await context.SaveChangesAsync();
    }
}
