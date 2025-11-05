using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectPulse.Core.Entities;
using ProjectPulse.Core.Interfaces;

namespace ProjectPulse.Wpf.ViewModels;

/// <summary>
/// ViewModel for managing projects.
/// </summary>
public partial class ProjectsViewModel : ObservableObject
{
    private readonly IProjectRepository _projectRepository;

    [ObservableProperty]
    private ObservableCollection<Project> _projects = new();

    [ObservableProperty]
    private Project? _selectedProject;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectsViewModel"/> class.
    /// </summary>
    /// <param name="projectRepository">The project repository.</param>
    public ProjectsViewModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
        LoadProjects();
    }

    [RelayCommand]
    private async Task LoadProjects()
    {
        var projects = await _projectRepository.GetAllAsync();
        Projects = new ObservableCollection<Project>(projects);
    }

    // Further implementation for Add/Edit/Delete would go here
}
