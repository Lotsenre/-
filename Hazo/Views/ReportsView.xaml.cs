using System.Windows.Controls;
using System.Windows.Input;
using Hazo.ViewModels;

namespace Hazo.Views;

public partial class ReportsView : UserControl
{
    public ReportsView() { InitializeComponent(); }

    private void PeriodMonth_Click(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ReportsViewModel vm) vm.ActivePeriod = "month";
    }

    private void PeriodQuarter_Click(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ReportsViewModel vm) vm.ActivePeriod = "quarter";
    }

    private void PeriodYear_Click(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ReportsViewModel vm) vm.ActivePeriod = "year";
    }
}
