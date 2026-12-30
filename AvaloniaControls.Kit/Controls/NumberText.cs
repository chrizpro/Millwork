using System.Globalization;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Formats a number from a property that takes either a specifier, <c>N0</c>, or a whole composite string, <c>{0:N0} km</c>.</summary>
internal static class NumberText
{
    public static string Format(double value, string? format, string fallback = "0.##") =>
        string.IsNullOrEmpty(format) ? value.ToString(fallback, CultureInfo.CurrentCulture)
        : format.Contains('{') ? string.Format(CultureInfo.CurrentCulture, format, value)
        : value.ToString(format, CultureInfo.CurrentCulture);
}
