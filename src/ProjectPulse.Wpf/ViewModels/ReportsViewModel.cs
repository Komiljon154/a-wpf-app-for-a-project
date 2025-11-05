using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectPulse.Core.Entities;
using ProjectPulse.Core.Interfaces;

namespace ProjectPulse.Wpf.ViewModels;

/// <summary>
/// ViewModel for displaying generated reports.
/// </summary>
public partial class ReportsViewModel : ObservableObject
{
    private readonly IReportRepository _reportRepository;

    [ObservableProperty]
    private ObservableCollection<Report> _reports = new();

    [ObservableProperty]
    private Report? _selectedReport;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportsViewModel"/> class.
    /// </summary>
    /// <param name="reportRepository">The report repository.</param>
    public ReportsViewModel(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
        LoadReports();
    }

    [RelayCommand]
    private async Task LoadReports()
    {
        var reports = await _reportRepository.GetAllAsync();
        Reports = new ObservableCollection<Report>(reports);
    }
}
