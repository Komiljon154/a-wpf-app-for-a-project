using CommunityToolkit.Mvvm.ComponentModel;

namespace ProjectPulse.Wpf.Services;

/// <summary>
/// Defines the contract for a navigation service.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// Gets the current view model.
    /// </summary>
    ObservableObject CurrentViewModel { get; }

    /// <summary>
    /// Navigates to a specified view model.
    /// </summary>
    /// <typeparam name="TViewModel">The type of the view model to navigate to.</typeparam>
    void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
}
