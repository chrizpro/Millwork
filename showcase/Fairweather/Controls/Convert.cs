using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Fairweather.Controls;

/// <summary>One-line converters for bindings.</summary>
public static class Convert
{
    public static readonly IValueConverter NotZero = new FuncValueConverter<int?, bool>(count => count is > 0);
    public static readonly IValueConverter Percent = new FuncValueConverter<double, string>(value => $"{value * 100:0}%");
    public static readonly IValueConverter Clock = new FuncValueConverter<double, string>(ClockText);
    public static readonly IValueConverter Brush = new FuncValueConverter<Color, IBrush>(color => new SolidColorBrush(color));
    public static readonly IValueConverter Glyph = new FuncValueConverter<string?, object?>(kind => kind is null ? null : new Glyph { Kind = kind });

    public static readonly IValueConverter Umbrella = new FuncValueConverter<bool?, string>(up => up == true ? "Umbrella up" : "Umbrella down");
    public static readonly Func<int, string> Unread = count => count == 1 ? "1 unread" : $"{count} unread";

    public static string ClockText(double hour)
    {
        var minutes = (int)Math.Round((hour % 24 + 24) % 24 * 60) % 1440;
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }
}
