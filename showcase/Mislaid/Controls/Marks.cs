using Avalonia.Media;

namespace Mislaid.Controls;

/// <summary>Shapes for the ratings, drawn on the same 24 by 24 square as the stars they replace.</summary>
public static class Marks
{
    public static Geometry Heart { get; } = Geometry.Parse("M12,21 C5,15.5 2,12 2,8 A5,5 0 0 1 12,6 A5,5 0 0 1 22,8 C22,12 19,15.5 12,21 Z");
    public static Geometry Diamond { get; } = Geometry.Parse("M12,2 L22,12 L12,22 L2,12 Z");
    public static Geometry Square { get; } = Geometry.Parse("M3,3 H21 V21 H3 Z");
}
