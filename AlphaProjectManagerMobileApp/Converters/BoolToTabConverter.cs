using System.Globalization;

namespace AlphaProjectManagerMobileApp.Converters;

public class BoolToTabColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isActive && isActive)
            return Color.FromArgb("#3498DB"); // SecondaryColor
        
        return Color.FromArgb("#7F8C8D"); // TextSecondaryColor
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}