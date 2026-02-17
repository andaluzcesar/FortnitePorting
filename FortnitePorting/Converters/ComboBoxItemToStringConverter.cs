using Avalonia.Controls;
using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace FortnitePorting.Converters;

public class ComboBoxItemToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ComboBoxItem item)
            return item.Content?.ToString() ?? "";

        return value?.ToString() ?? "";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return new ComboBoxItem { Content = value?.ToString() ?? "" };
    }
}
//fix identity