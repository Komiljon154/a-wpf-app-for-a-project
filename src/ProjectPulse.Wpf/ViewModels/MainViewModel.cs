using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectPulse.Wpf.Services;

namespace ProjectPulse.Wpf.ViewModels;

/// <summary>
/// The main view model for the application shell.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    /// <summary>
    /// Gets the current view model to be displayed.
    /// </summary>
    public ObservableObject CurrentViewModel => _navigationService.CurrentViewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class.
    /// </summary>
    /// <param name="navigationService">The navigation service.</param>
    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(INavigationService.CurrentViewModel))
            {
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        };

        // Set initial view
        NavigateToDashboard();
    }

    /// <summary>
    /// Command to navigate to the Dashboard view.
    /// </summary>
    [RelayCommand]
    private void NavigateToDashboard()
    {
        _navigationService.NavigateTo<DashboardViewModel>();
    }

    /// <summary>
    /// Command to navigate to the Projects view.
    /// </summary>
    [RelayCommand]
    private void NavigateToProjects()
    {
        _navigationService.NavigateTo<ProjectsViewModel>();
    }

    /// <summary>
    /// Command to navigate to the Reports view.
    /// </summary>
    [RelayCommand]
    private void NavigateToReports()
    {
        _navigationService.NavigateTo<ReportsViewModel>();
    }
}
