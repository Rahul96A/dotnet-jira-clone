using JiraDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace JiraDashboard.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Sprint> Sprints => Set<Sprint>();
    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Label> Labels => Set<Label>();
    public DbSet<IssueLabel> IssueLabels => Set<IssueLabel>();
    public DbSet<IssueAttachment> IssueAttachments => Set<IssueAttachment>();
    public DbSet<IssueLink> IssueLinks => Set<IssueLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // IssueLabel composite key
        modelBuilder.Entity<IssueLabel>()
            .HasKey(il => new { il.IssueId, il.LabelId });

        // Issue self-referencing (parent/child)
        modelBuilder.Entity<Issue>()
            .HasOne(i => i.ParentIssue)
            .WithMany(i => i.SubIssues)
            .HasForeignKey(i => i.ParentIssueId)
            .OnDelete(DeleteBehavior.Restrict);

        // Issue -> Assignee
        modelBuilder.Entity<Issue>()
            .HasOne(i => i.Assignee)
            .WithMany(u => u.AssignedIssues)
            .HasForeignKey(i => i.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Issue -> Reporter
        modelBuilder.Entity<Issue>()
            .HasOne(i => i.Reporter)
            .WithMany(u => u.ReportedIssues)
            .HasForeignKey(i => i.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        // IssueLink source/target
        modelBuilder.Entity<IssueLink>()
            .HasOne(l => l.SourceIssue)
            .WithMany(i => i.LinkedIssues)
            .HasForeignKey(l => l.SourceIssueId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<IssueLink>()
            .HasOne(l => l.TargetIssue)
            .WithMany(i => i.LinkedByIssues)
            .HasForeignKey(l => l.TargetIssueId)
            .OnDelete(DeleteBehavior.Restrict);

        // Enum conversions
        modelBuilder.Entity<Issue>()
            .Property(i => i.Type)
            .HasConversion<string>();

        modelBuilder.Entity<Issue>()
            .Property(i => i.Priority)
            .HasConversion<string>();

        modelBuilder.Entity<Issue>()
            .Property(i => i.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Sprint>()
            .Property(s => s.Status)
            .HasConversion<string>();
    }
}
