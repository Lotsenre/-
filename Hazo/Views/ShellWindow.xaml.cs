using System.Windows;
using Hazo.Services;
using Hazo.ViewModels;

namespace Hazo.Views;

public partial class ShellWindow : Window
{
    private readonly INavigationService _navigationService;

    public ShellWindow(INavigationService navigationService)
    {
        InitializeComponent();
        _navigationService = navigationService;
        _navigationService.CurrentViewModelChanged += vm =>
        {
            if (vm is LoginViewModel or MainViewModel)
                DataContext = new { CurrentViewModel = vm };
        };
        DataContext = new { CurrentViewModel = _navigationService.CurrentViewModel };
    }
}
