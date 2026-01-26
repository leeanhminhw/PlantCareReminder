using System;
using System.Collections.Generic;
using System.Text;

using System.Globalization;
using Microsoft.Maui.Controls;

namespace PlantCareReminder.Converters;

public class BoolToTextDecorationConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && b
            ? TextDecorations.Strikethrough
            : TextDecorations.None;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
