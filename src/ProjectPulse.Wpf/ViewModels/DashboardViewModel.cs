using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using ProjectPulse.Core.Entities;
using ProjectPulse.Core.Interfaces;
using SkiaSharp;

namespace ProjectPulse.Wpf.ViewModels;

/// <summary>
/// ViewModel for the Dashboard view, responsible for data visualization.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    private readonly IProjectRepository _projectRepository;

    [ObservableProperty]
    private ISeries[] _projectStatusSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private ISeries[] _taskCompletionSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private int _totalProjects;

    [ObservableProperty]
    private int _completedTasks;

    [ObservableProperty]
    private int _pendingTasks;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashboardViewModel"/> class.
    /// </summary>
    /// <param name="projectRepository">The project repository.</param>
    public DashboardViewModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
        LoadDashboardData();
    }

    private async void LoadDashboardData()
    {
        var projects = await _projectRepository.GetAllAsync();

        TotalProjects = projects.Count;
        var allTasks = projects.SelectMany(p => p.Tasks).ToList();
        CompletedTasks = allTasks.Count(t => t.IsCompleted);
        PendingTasks = allTasks.Count(t => !t.IsCompleted);

        // Project Status Pie Chart
        var statusCounts = projects.GroupBy(p => p.Status)
                                   .Select(g => new { Status = g.Key, Count = g.Count() })
                                   .ToList();

        ProjectStatusSeries = statusCounts.Select(s => new PieSeries<int> { Values = new[] { s.Count }, Name = s.Status.ToString() }).ToArray();

        // Task Completion Donut Chart
        TaskCompletionSeries = new ISeries[]
        {
            new PieSeries<int> { Values = new[] { CompletedTasks }, Name = "Completed", Fill = new SolidColorPaint(SKColors.Green) },
            new PieSeries<int> { Values = new[] { PendingTasks }, Name = "Pending", Fill = new SolidColorPaint(SKColors.Orange) }
        };
    }
}
