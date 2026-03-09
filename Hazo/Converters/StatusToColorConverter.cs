using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Hazo.Converters;

public class StatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "new" or "planned" => new SolidColorBrush(Color.FromRgb(0xB7, 0xB8, 0xBB)),        // Cloudy Sky
            "processing" => new SolidColorBrush(Color.FromRgb(0xE0, 0xA0, 0x30)),                // Orange/Yellow
            "shipped" or "in_transit" => new SolidColorBrush(Color.FromRgb(0x4E, 0xC9, 0x6B)),   // Green
            "delivered" or "completed" => new SolidColorBrush(Color.FromRgb(0x59, 0x5D, 0x66)),   // Alaska Gray
            "cancelled" => new SolidColorBrush(Color.FromRgb(0xE0, 0x50, 0x50)),                  // Red
            _ => new SolidColorBrush(Color.FromRgb(0xB7, 0xB8, 0xBB))
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class StatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "new" => "Новый",
            "processing" => "В обработке",
            "shipped" => "Отгружен",
            "in_transit" => "В пути",
            "delivered" => "Доставлен",
            "cancelled" => "Отменён",
            "planned" => "Запланирован",
            "completed" => "Завершён",
            _ => value?.ToString() ?? ""
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ActivePageConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var active = value?.ToString() ?? "";
        var page = parameter?.ToString() ?? "";
        return active == page;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ActivePageToBrushConverter : IValueConverter
{
    private static readonly System.Windows.Media.SolidColorBrush ActiveBg = new(Color.FromArgb(0x40, 0x59, 0x5D, 0x66));
    private static readonly System.Windows.Media.SolidColorBrush InactiveBg = new(Colors.Transparent);
    private static readonly System.Windows.Media.SolidColorBrush ActiveFg = new(Color.FromRgb(0xD7, 0xD7, 0xD6));
    private static readonly System.Windows.Media.SolidColorBrush InactiveFg = new(Color.FromRgb(0xB7, 0xB8, 0xBB));

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var active = value?.ToString() ?? "";
        var page = parameter?.ToString() ?? "";
        var isActive = active == page;
        var isBg = targetType == typeof(System.Windows.Media.Brush) || targetType == typeof(System.Windows.Media.SolidColorBrush);
        // parameter format: "PageName|bg" or "PageName|fg"
        if (page.Contains('|'))
        {
            var parts = page.Split('|');
            page = parts[0];
            isActive = active == page;
            return parts[1] == "bg"
                ? (isActive ? ActiveBg : InactiveBg)
                : (isActive ? ActiveFg : InactiveFg);
        }
        return isActive ? ActiveBg : InactiveBg;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class IntToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is int n && n > 0 ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class NotNullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is string s && !string.IsNullOrEmpty(s)
            ? System.Windows.Visibility.Visible
            : System.Windows.Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
