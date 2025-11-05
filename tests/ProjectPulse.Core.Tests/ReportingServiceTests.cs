using Moq;
using ProjectPulse.Core.Entities;
using ProjectPulse.Core.Interfaces;
using ProjectPulse.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;

namespace ProjectPulse.Core.Tests;

public class ReportingServiceTests
{
    private readonly Mock<IProjectRepository> _mockProjectRepo;
    private readonly Mock<IReportRepository> _mockReportRepo;
    private readonly ReportingService _reportingService;

    public ReportingServiceTests()
    {
        _mockProjectRepo = new Mock<IProjectRepository>();
        _mockReportRepo = new Mock<IReportRepository>();
        var logger = new NullLogger<ReportingService>();
        _reportingService = new ReportingService(_mockProjectRepo.Object, _mockReportRepo.Object, logger);
    }

    [Fact]
    public async Task GenerateProjectSummaryReport_ShouldCreateAndSaveReport()
    {
        // Arrange
        var projects = new List<Project>
        {
            new Project { Status = ProjectStatus.InProgress, Tasks = new List<TaskItem> { new TaskItem { IsCompleted = true } } },
            new Project { Status = ProjectStatus.Completed, Tasks = new List<TaskItem> { new TaskItem { IsCompleted = false } } },
            new Project { Status = ProjectStatus.InProgress, Tasks = new List<TaskItem>() }
        };
        _mockProjectRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

        Report? capturedReport = null;
        _mockReportRepo.Setup(r => r.AddAsync(It.IsAny<Report>()))
                       .Callback<Report>(r => capturedReport = r)
                       .Returns(Task.CompletedTask);

        // Act
        await _reportingService.GenerateProjectSummaryReport();

        // Assert
        _mockReportRepo.Verify(r => r.AddAsync(It.IsAny<Report>()), Times.Once);
        capturedReport.Should().NotBeNull();
        capturedReport.ReportType.Should().Be("ProjectSummary");

        var content = JsonDocument.Parse(capturedReport.Content);
        content.RootElement.GetProperty("TotalProjects").GetInt32().Should().Be(3);
        content.RootElement.GetProperty("CompletedTasks").GetInt32().Should().Be(1);
        content.RootElement.GetProperty("PendingTasks").GetInt32().Should().Be(1);
        content.RootElement.GetProperty("ProjectsByStatus").GetProperty("InProgress").GetInt32().Should().Be(2);
        content.RootElement.GetProperty("ProjectsByStatus").GetProperty("Completed").GetInt32().Should().Be(1);
    }
}
