using System;
using System.Collections.Generic;
using System.Text;

using System.Globalization;
using Microsoft.Maui.Controls;

namespace PlantCareReminder.Converters;

public class PlantStatusToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && b
            ? Colors.Green
            : Colors.Black;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
