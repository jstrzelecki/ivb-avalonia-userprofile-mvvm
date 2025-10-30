using Avalonia.Controls;
using Avalonia.ReactiveUI;
using UserProfile_git.ViewModels;

namespace UserProfilegit.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
