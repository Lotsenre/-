using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Hazo.Models;
using Hazo.ViewModels;

namespace Hazo.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void Notification_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Notification n && DataContext is MainViewModel vm)
            vm.MarkReadCommand.Execute(n);
    }
}
