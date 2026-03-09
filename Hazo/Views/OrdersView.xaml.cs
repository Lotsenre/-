using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Hazo.ViewModels;

namespace Hazo.Views;

public partial class OrdersView : UserControl
{
    public OrdersView() { InitializeComponent(); }

    private OrdersViewModel? Vm => DataContext as OrdersViewModel;
    private void FilterAll_Click(object sender, RoutedEventArgs e) { if (Vm != null) Vm.FilterStatus = null; }
    private void FilterInTransit_Click(object sender, MouseButtonEventArgs e) { if (Vm != null) Vm.FilterStatus = "in_transit"; }
    private void FilterNew_Click(object sender, MouseButtonEventArgs e) { if (Vm != null) Vm.FilterStatus = "pending"; }
    private void FilterDelivered_Click(object sender, MouseButtonEventArgs e) { if (Vm != null) Vm.FilterStatus = "delivered"; }
}
