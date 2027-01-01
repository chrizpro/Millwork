using Avalonia.Platform;
using SkiaSharp;

namespace Fixer;

/// <summary>Everything that is done to a photo. The numbers go from -100 to 100, or from 0 to 100.</summary>
public sealed record Recipe
{
    public static readonly Recipe Plain = new();
    public double Exposure { get; init; }
    public double Contrast { get; init; }
    public double Highlights { get; init; }
    public double Shadows { get; init; }
    public double Warmth { get; init; }
    public double Tint { get; init; }
    public double Saturation { get; init; }
    public bool IsMono { get; init; }
    /// <summary>The colored glass in front of the lens: none, yellow, orange, red, green or blue.</summary>
    public int Glass { get; init; }
    /// <summary>The bath after the print: none, sepia, selenium or blue.</summary>
    public int Bath { get; init; }
    public double Fade { get; init; }
    public double Grain { get; init; }
    public double Vignette { get; init; }
    public double Turn { get; init; }
    /// <summary>The cut: as it is, 3:2, 16:9 or square.</summary>
    public int Cut { get; init; }
}

/// <summary>
/// Turns a photo and a recipe into a print. A recipe becomes two sets of curves with a color matrix between them, which Skia
/// can do on any device. The dark corners and the grain are painted over that.
/// </summary>
public static class Lab
{
    private static readonly float[][] Glasses = [[.299f, .587f, .114f], [.42f, .52f, .06f], [.62f, .40f, -.02f], [.98f, .16f, -.14f], [.10f, .84f, .06f], [.02f, .22f, .76f]];
    private static readonly float[][] Baths = [[.5f, .5f, .5f], [.64f, .47f, .30f], [.53f, .46f, .52f], [.30f, .48f, .66f]];
    private static readonly double?[] Cuts = [null, 3 / 2d, 16 / 9d, 1];
    private static readonly Dictionary<string, SKImage> Negatives = [];
    private static readonly SKImage Specks = MakeSpecks();

    /// <summary>Opens a photo of the app once and keeps it.</summary>
    public static SKImage Open(string name)
    {
        if (Negatives.TryGetValue(name, out var image)) return image; using var stream = AssetLoader.Open(new Uri($"avares://Fixer/Assets/{name}.jpg")); return Negatives[name] = Read(stream)!;
    }

    /// <summary>Reads a picture, stands it upright and makes a very large one smaller.</summary>
    public static SKImage? Read(Stream stream)
    {
        using var data = SKData.Create(stream); using var codec = SKCodec.Create(data); if (codec is null) return null; using var bitmap = SKBitmap.Decode(codec); if (bitmap is null) return null;
        var turn = codec.EncodedOrigin switch { SKEncodedOrigin.RightTop => 90, SKEncodedOrigin.BottomRight => 180, SKEncodedOrigin.LeftBottom => 270, _ => 0 };
        var scale = Math.Min(1, 1800f / Math.Max(bitmap.Width, bitmap.Height)); int w = (int)(bitmap.Width * scale), h = (int)(bitmap.Height * scale); var isSide = turn is 90 or 270;
        using var surface = SKSurface.Create(new SKImageInfo(isSide ? h : w, isSide ? w : h, SKColorType.Rgba8888, SKAlphaType.Opaque)); var c = surface.Canvas;
        c.Translate(isSide ? h / 2f : w / 2f, isSide ? w / 2f : h / 2f); c.RotateDegrees(turn); using var paint = new SKPaint { FilterQuality = SKFilterQuality.High }; c.DrawBitmap(bitmap, new SKRect(-w / 2f, -h / 2f, w / 2f, h / 2f), paint); return surface.Snapshot();
    }

    public static double Ratio(SKImage negative, Recipe recipe) => Cuts[recipe.Cut] is { } cut ? negative.Width < negative.Height ? 1 / cut : cut : (double)negative.Width / negative.Height;

    /// <summary>Puts the negative in the enlarger: cut, straight and at the size of the paper. Nothing is done to its colors yet.</summary>
    public static SKImage Enlarge(SKImage negative, int width, int height, double turn, double zoom = 1, double x = .5, double y = .5)
    {
        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Opaque)); var c = surface.Canvas; var a = Math.Abs(turn) * Math.PI / 180;
        var full = Math.Max((width * Math.Cos(a) + height * Math.Sin(a)) / negative.Width, (width * Math.Sin(a) + height * Math.Cos(a)) / negative.Height);
        c.Translate((float)(width / 2d - (x - .5) * width * zoom), (float)(height / 2d - (y - .5) * height * zoom)); c.RotateDegrees((float)turn); c.Scale((float)(full * zoom));
        using var paint = new SKPaint { FilterQuality = SKFilterQuality.High, IsAntialias = true }; c.DrawImage(negative, -negative.Width / 2f, -negative.Height / 2f, paint); return surface.Snapshot();
    }

    private static double Ramp(double from, double to, double x) { var t = Math.Clamp((x - from) / (to - from), 0, 1); return t * t * (3 - 2 * t); }
    private static double Mix(double a, double b, double t) => a + (b - a) * t;
    private static byte Byte(double value) => (byte)Math.Round(Math.Clamp(value, 0, 1) * 255);
    private static byte[] Table(Func<double, double> curve) { var table = new byte[256]; for (var i = 0; i < 256; i++) table[i] = Byte(curve(i / 255d)); return table; }

    /// <summary>What happens to one color between the negative and the paper: light first, then highlights, shadows and contrast.</summary>
    private static byte[] Curve(Recipe r, double gain)
    {
        double exposure = r.Exposure / 100 * 2.2, high = r.Highlights / 100, low = r.Shadows / 100, contrast = r.Contrast / 100;
        return Table(x =>
        {
            var light = Math.Pow(x, 2.2) * Math.Pow(2, exposure) * gain; light = Mix(light, 1 - Math.Exp(-light * 1.35), Math.Clamp(exposure * .4, 0, .7)); var c = Math.Pow(Math.Clamp(light, 0, 1), 1 / 2.2);
            c += high * .3 * Ramp(.42, 1, c) * (high > 0 ? 1 : c); c += low * .36 * (1 - Ramp(0, .62, c)) * (c + .12); c = Math.Clamp(c, 0, 1);
            var steep = c * c * (3 - 2 * c); steep = Mix(steep, steep * steep * (3 - 2 * steep), .55); return contrast > 0 ? Mix(c, steep, contrast) : Mix(c, .5 + (c - .5) * .35, -contrast);
        });
    }

    /// <summary>The bath gives each gray a color, and fading lifts the black.</summary>
    private static byte[] Finish(Recipe r, int color)
    {
        double fade = r.Fade / 100, bath = Baths[r.Bath][color], lift = new[] { .17, .15, .14 }[color];
        return Table(x => { var c = r.Bath == 0 ? x : Mix(x, x < .5 ? bath * 2 * x : Mix(bath, 1 - (1 - bath) * .12, (x - .5) * 2), .9); return c * (1 - fade * .3) + fade * lift; });
    }

    private static SKColorFilter Filter(Recipe r)
    {
        double warmth = r.Warmth / 100, tint = r.Tint / 100, more = r.Saturation / 100 * (r.Saturation > 0 ? 1.3 : 1) + 1; var g = Glasses[r.Glass]; var matrix = new float[20]; matrix[18] = 1;
        for (var row = 0; row < 3; row++) for (var from = 0; from < 3; from++) matrix[row * 5 + from] = r.IsMono ? g[from] : (float)(Glasses[0][from] * (1 - more) + (row == from ? more : 0));
        using var tone = SKColorFilter.CreateTable(null, Curve(r, 1 + warmth * .5), Curve(r, 1 - tint * .3 - Math.Max(0, warmth) * .16), Curve(r, 1 - warmth * .5)); using var mix = SKColorFilter.CreateColorMatrix(matrix); using var last = SKColorFilter.CreateTable(null, Finish(r, 0), Finish(r, 1), Finish(r, 2));
        using var first = SKColorFilter.CreateCompose(mix, tone); return SKColorFilter.CreateCompose(last, first);
    }

    /// <summary>Gray noise, soft at the ends, that repeats every 256 pixels.</summary>
    private static SKImage MakeSpecks()
    {
        var dice = new Random(400); using var bitmap = new SKBitmap(new SKImageInfo(256, 256, SKColorType.Rgba8888, SKAlphaType.Opaque)); var bytes = new byte[256 * 256 * 4];
        for (var i = 0; i < bytes.Length; i += 4) { var speck = Byte(.5 + (dice.NextDouble() + dice.NextDouble() + dice.NextDouble() - 1.5) * .62); bytes[i] = bytes[i + 1] = bytes[i + 2] = speck; bytes[i + 3] = 255; }
        System.Runtime.InteropServices.Marshal.Copy(bytes, 0, bitmap.GetPixels(), bytes.Length); return SKImage.FromBitmap(bitmap);
    }

    /// <summary>Paints the print over the whole canvas. <paramref name="unit"/> is the size of a grain in pixels.</summary>
    public static void Develop(SKCanvas c, SKImage enlarged, Recipe r, float unit = 1)
    {
        var all = SKRect.Create(enlarged.Width, enlarged.Height); using (var filter = Filter(r)) using (var paint = new SKPaint { ColorFilter = filter }) c.DrawImage(enlarged, 0, 0, paint);
        if (r.Vignette > 0)
        {
            var edge = Byte(1 - r.Vignette / 100 * .92); var middle = Byte(1 - r.Vignette / 100 * .3); c.Save(); c.Translate(all.MidX, all.MidY); c.Scale(1, all.Height / all.Width * 1.06f);
            using var shader = SKShader.CreateRadialGradient(default, all.Width * .74f, [SKColors.White, SKColors.White, new(middle, middle, middle), new(edge, edge, edge)], [0, .38f, .7f, 1], SKShaderTileMode.Clamp); using var paint = new SKPaint { Shader = shader, BlendMode = SKBlendMode.Multiply, IsDither = true };
            c.DrawRect(SKRect.Create(-all.Width, -all.Height * 1.5f, all.Width * 2, all.Height * 3), paint); c.Restore();
        }
        if (r.Grain > 0) { using var shader = Specks.ToShader(SKShaderTileMode.Repeat, SKShaderTileMode.Repeat, SKMatrix.CreateScale(Math.Max(1, unit), Math.Max(1, unit))); using var paint = new SKPaint { Shader = shader, BlendMode = SKBlendMode.Overlay, Color = SKColors.White.WithAlpha(Byte(r.Grain / 100 * .8)) }; c.DrawRect(all, paint); }
    }

    /// <summary>The finished print as pixels, for the graph and for a file.</summary>
    public static SKImage Print(SKImage negative, Recipe recipe, int longest)
    {
        var ratio = Ratio(negative, recipe); int w = ratio >= 1 ? longest : (int)(longest * ratio), h = ratio >= 1 ? (int)(longest / ratio) : longest;
        using var enlarged = Enlarge(negative, w, h, recipe.Turn); using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Opaque)); Develop(surface.Canvas, enlarged, recipe, longest / 900f); return surface.Snapshot();
    }

    /// <summary>How many pixels there are of each brightness, for red, green and blue.</summary>
    public static double[][] Count(SKImage negative, Recipe recipe)
    {
        using var print = Print(negative, recipe with { Grain = 0 }, 150); using var pixels = SKBitmap.FromImage(print); var bytes = pixels.GetPixelSpan(); var isBlueFirst = pixels.ColorType == SKColorType.Bgra8888; var counts = new[] { new double[64], new double[64], new double[64] };
        for (var i = 0; i + 3 < bytes.Length; i += 4) { counts[isBlueFirst ? 2 : 0][bytes[i] >> 2]++; counts[1][bytes[i + 1] >> 2]++; counts[isBlueFirst ? 0 : 2][bytes[i + 2] >> 2]++; }
        return counts;
    }
}
