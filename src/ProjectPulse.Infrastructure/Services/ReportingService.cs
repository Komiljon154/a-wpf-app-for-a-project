using System.Text.Json;
using Microsoft.Extensions.Logging;
using ProjectPulse.Core.Entities;
using ProjectPulse.Core.Interfaces;
using ProjectPulse.Core.Services;

namespace ProjectPulse.Infrastructure.Services;

/// <summary>
/// Implements the IReportingService to generate and store project summary reports.
/// </summary>
public class ReportingService : IReportingService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IReportRepository _reportRepository;
    private readonly ILogger<ReportingService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportingService"/> class.
    /// </summary>
    /// <param name="projectRepository">The project repository.</param>
    /// <param name="reportRepository">The report repository.</param>
    /// <param name="logger">The logger.</param>
    public ReportingService(IProjectRepository projectRepository, IReportRepository reportRepository, ILogger<ReportingService> logger)
    {
        _projectRepository = projectRepository;
        _reportRepository = reportRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task GenerateProjectSummaryReport()
    {
        _logger.LogInformation("Generating project summary report...");
        try
        {
            var projects = await _projectRepository.GetAllAsync();

            var summary = new
            {
                TotalProjects = projects.Count,
                ProjectsByStatus = projects.GroupBy(p => p.Status)
                                           .ToDictionary(g => g.Key.ToString(), g => g.Count()),
                CompletedTasks = projects.SelectMany(p => p.Tasks).Count(t => t.IsCompleted),
                PendingTasks = projects.SelectMany(p => p.Tasks).Count(t => !t.IsCompleted),
                ReportGeneratedTimestamp = DateTime.UtcNow
            };

            var reportContent = JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });

            var report = new Report
            {
                Id = Guid.NewGuid(),
                Name = $"Project Summary - {DateTime.UtcNow:yyyy-MM-dd}",
                GeneratedAt = DateTime.UtcNow,
                Content = reportContent,
                ReportType = "ProjectSummary"
            };

            await _reportRepository.AddAsync(report);
            _logger.LogInformation("Successfully generated and saved project summary report.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while generating the project summary report.");
        }
    }
}
