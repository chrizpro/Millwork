using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Millwork.Controls;

namespace Mislaid.Controls;

/// <summary>The fixed things on the tag bench.</summary>
public static class Benchwork
{
    public static IReadOnlyList<Color> Cards { get; } = [.. new[] { "#F6D9A0", "#FFFFFF", "#FFC917", "#BFDBEA", "#F3B8C4", "#C9DDB4", "#D9D3C7", "#142834" }.Select(Color.Parse)];
    public static IReadOnlyList<Color> Inks { get; } = [.. new[] { "#4A3410", "#142834", "#0B5580", "#8A1538", "#1F5B33", "#FFFFFF" }.Select(Color.Parse)];
    /// <summary>The press has no yellow.</summary>
    public static Func<Color, bool> CanPrint { get; } = color => color is not { R: > 200, G: > 170, B: < 90 };
    public static Func<int, bool> CanOpenDrawer { get; } = index => index != 2;
    public static ISliderScale Copies { get; } = new LogarithmicSliderScale();
    /// <summary>A palette has nothing selected when the color is not one of its own. That is not a color to cut a tag from.</summary>
    public static IValueConverter NullToNothing { get; } = new Keep();
    public static IImage Portrait { get; } = Draw();

    private sealed class Keep : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) => value;
        public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture) => value ?? BindingOperations.DoNothing;
    }

    /// <summary>A photograph, near enough: stripes of the station's colors.</summary>
    private static WriteableBitmap Draw()
    {
        var picture = new WriteableBitmap(new PixelSize(96, 64), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Opaque);
        using var pixels = picture.Lock();
        var row = new int[96];
        for (var y = 0; y < 64; y++)
        {
            for (var x = 0; x < 96; x++) row[x] = unchecked((int)(((x + y) / 12 % 3) switch { 0 => 0xFFFFC917, 1 => 0xFF0B5580, _ => 0xFF142834 }));
            System.Runtime.InteropServices.Marshal.Copy(row, 0, pixels.Address + y * pixels.RowBytes, 96);
        }
        return picture;
    }
}
