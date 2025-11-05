using System.Windows.Controls;

namespace ProjectPulse.Wpf.Views;

/// <summary>
/// Interaction logic for DashboardView.xaml
/// </summary>
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }
}

// Dummy class for design-time data context
namespace ProjectPulse.Wpf.ViewModels
{
    public class StatCardViewModel
    {
        public string Title { get; set; } = "";
        public string Value { get; set; } = "";
    }
}
