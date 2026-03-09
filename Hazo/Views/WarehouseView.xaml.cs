using System.Windows.Controls;
using System.Windows.Input;
using Hazo.Models;
using Hazo.ViewModels;

namespace Hazo.Views;

public partial class WarehouseView : UserControl
{
    public WarehouseView() { InitializeComponent(); }

    private void StockCell_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is System.Windows.FrameworkElement fe && fe.DataContext is WarehouseStock stock
            && DataContext is WarehouseViewModel vm)
        {
            vm.SelectedStock = stock;
        }
    }
}
