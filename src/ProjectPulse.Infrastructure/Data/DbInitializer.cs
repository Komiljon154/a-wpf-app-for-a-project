using Microsoft.EntityFrameworkCore;
using ProjectPulse.Core.Entities;

namespace ProjectPulse.Infrastructure.Data;

/// <summary>
/// Utility class to initialize and seed the database.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Initializes and seeds the database with sample data.
    /// </summary>
    /// <param name="context">The database context.</param>
    public static async Task Initialize(ApplicationDbContext context)
    {
        // Apply pending migrations
        await context.Database.MigrateAsync();

        // Check if data already exists
        if (await context.Projects.AnyAsync()) return;

        var projects = new List<Project>
        {
            new Project
            {
                Id = Guid.NewGuid(), Name = "Corporate Website Redesign", Description = "Complete overhaul of the public-facing website.",
                StartDate = DateTime.UtcNow.AddDays(-30), DueDate = DateTime.UtcNow.AddDays(60), Status = ProjectStatus.InProgress,
                Tasks = new List<TaskItem>
                {
                    new TaskItem { Id = Guid.NewGuid(), Title = "Design new homepage mockups", IsCompleted = true, DueDate = DateTime.UtcNow.AddDays(-20) },
                    new TaskItem { Id = Guid.NewGuid(), Title = "Develop front-end components", IsCompleted = false, DueDate = DateTime.UtcNow.AddDays(15) },
                    new TaskItem { Id = Guid.NewGuid(), Title = "Setup CMS and backend services", IsCompleted = false, DueDate = DateTime.UtcNow.AddDays(30) }
                }
            },
            new Project
            {
                Id = Guid.NewGuid(), Name = "Mobile App Development", Description = "Create a new cross-platform mobile app for customers.",
                StartDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(120), Status = ProjectStatus.NotStarted,
                Tasks = new List<TaskItem>
                {
                    new TaskItem { Id = Guid.NewGuid(), Title = "Finalize feature list", IsCompleted = true, DueDate = DateTime.UtcNow.AddDays(5) },
                    new TaskItem { Id = Guid.NewGuid(), Title = "UI/UX design phase", IsCompleted = false, DueDate = DateTime.UtcNow.AddDays(30) }
                }
            },
            new Project
            {
                Id = Guid.NewGuid(), Name = "Q2 Marketing Campaign", Description = "Launch a new marketing campaign for the new product line.",
                StartDate = DateTime.UtcNow.AddDays(-60), DueDate = DateTime.UtcNow.AddDays(-5), Status = ProjectStatus.Completed
            },
            new Project
            {
                Id = Guid.NewGuid(), Name = "Infrastructure Migration to Cloud", Description = "Migrate on-premise servers to Azure.",
                StartDate = DateTime.UtcNow.AddDays(-10), DueDate = DateTime.UtcNow.AddDays(45), Status = ProjectStatus.OnHold
            }
        };

        await context.Projects.AddRangeAsync(projects);
        await context.SaveChangesAsync();
    }
}
