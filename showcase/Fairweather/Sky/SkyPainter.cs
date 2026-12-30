using Avalonia.Platform;
using SkiaSharp;

namespace Fairweather.Sky;

/// <summary>Paints one frame with Skia. Used only from the render thread.</summary>
public sealed class SkyPainter
{
    private static readonly SKRuntimeEffect? Effect = Compile();
    private static readonly Lazy<SKTypeface> Display = new(() =>
        SKTypeface.FromStream(AssetLoader.Open(new Uri("avares://Fairweather/Assets/Fonts/BagelFatOne-Regular.ttf"))));
    private SKSurface? _buffer;
    private GRContext? _bufferContext;
    private SKSizeI _bufferSize;
    private readonly KeptLayer?[] _kept = new KeptLayer?[2];

    /// <summary>Paints every layer anew, for a picture that must not depend on how fast the machine is.</summary>
    public static bool IsExact { get; set; }

    /// <summary>Why the shader could not be used, or null.</summary>
    public static string? ShaderError { get; private set; }

    private static SKRuntimeEffect? Compile()
    {
        using var reader = new StreamReader(typeof(SkyPainter).Assembly.GetManifestResourceStream("sky.sksl")!);
        var effect = SKRuntimeEffect.Create(reader.ReadToEnd(), out var errors);
        if (effect is null) ShaderError = errors;
        return effect;
    }

    private static SKColor Tone(Vec3 v, float alpha = 1) => (SKColor)new SKColorF(v.X, v.Y, v.Z, alpha);

    private static float Measure(SKFont font, string text) { using var paint = new SKPaint(font); return paint.MeasureText(text); }

    public void Draw(SKCanvas canvas, GRContext? gpu, SkyFrame f)
    {
        if (f.Visible >= 2) DrawSky(canvas, gpu, f);
        if (f.Strip >= 1 && f.Visible < f.Height) DrawStrip(canvas, f);
    }

    /// <summary>Carries the sky's colors on down a narrow strip, without the cost of clouds.</summary>
    private static void DrawStrip(SKCanvas canvas, SkyFrame f)
    {
        var area = new SKRect(0, Math.Max(0, f.Visible - 150), f.Strip, f.Height);
        canvas.SaveLayer(area, null);
        using (var tones = new SKPaint { Shader = SKShader.CreateLinearGradient(new(0, 0), new(0, f.Height), [Tone(f.Tones.Zenith), Tone(f.Tones.Mid), Tone(f.Tones.Horizon)], [0, .5f, 1], SKShaderTileMode.Clamp) })
            canvas.DrawRect(area, tones);
        using (var fade = new SKPaint { BlendMode = SKBlendMode.DstIn, Shader = SKShader.CreateLinearGradient(new(0, f.Visible - 150), new(0, f.Visible), [SKColors.Transparent, SKColors.White], SKShaderTileMode.Clamp) })
            canvas.DrawRect(area, fade);
        canvas.Restore();
    }

    private void DrawSky(SKCanvas canvas, GRContext? gpu, SkyFrame f)
    {
        canvas.Save();
        canvas.ClipRect(new SKRect(0, 0, f.Width, f.Visible));
        var (lines, size, left, baseline) = LayoutWord(f);
        var band = f.Word.Length == 0 ? .74f : Math.Clamp((baseline + size * .13f) / f.Height, 0, 1);

        DrawLayer(canvas, gpu, f, 0, band);
        DrawStars(canvas, f);
        if (f.Flash > .02f) DrawBolt(canvas, f);
        DrawWord(canvas, f, lines, size, left, baseline);
        DrawLayer(canvas, gpu, f, 1, band);
        DrawRain(canvas, f);
        DrawSnow(canvas, f);
        canvas.Restore();
    }

    private void DrawLayer(SKCanvas canvas, GRContext? gpu, SkyFrame f, int layer, float band)
    {
        // Clouds are soft, so they are drawn small and stretched. That is most of the frame's cost.
        var matrix = canvas.TotalMatrix;
        var pixels = Math.Max(.5f, Math.Abs(matrix.ScaleX));
        var software = gpu is null || Effect is null;
        var target = f.Detail switch { SkyDetail.Light => 260_000f, SkyDetail.Balanced => 620_000f, _ => 2_400_000f } * (software && f.Detail != SkyDetail.Full ? .2f : 1f);
        var scale = Math.Min(pixels, MathF.Sqrt(target / Math.Max(1, f.Width * f.Visible)));
        var bufferSize = new SKSizeI(Math.Max(1, (int)(f.Width * scale)), Math.Max(1, (int)(f.Visible * scale)));
        using var smooth = new SKPaint { FilterQuality = SKFilterQuality.Medium };
        if (software)
        {
            canvas.DrawImage(SoftwareLayer(f, layer, band, bufferSize, f.Height * scale), new SKRect(0, 0, f.Width, f.Visible), smooth);
            return;
        }
        if (_buffer is null || bufferSize != _bufferSize || !ReferenceEquals(_bufferContext, gpu))
        {
            _buffer?.Dispose();
            var info = new SKImageInfo(bufferSize.Width, bufferSize.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
            _buffer = gpu is null ? null : SKSurface.Create(gpu, false, info);
            (_bufferSize, _bufferContext) = (bufferSize, gpu);
        }
        if (_buffer is null) return;

        var uniforms = new SKRuntimeEffectUniforms(Effect!)
        {
            ["uRes"] = new[] { f.Width * scale, f.Height * scale },
            ["uLayer"] = (float)layer, ["uTime"] = f.Time, ["uDrift"] = f.Drift, ["uCover"] = f.Cloud, ["uGloom"] = f.Gloom, ["uFog"] = f.Fog,
            ["uAurora"] = f.Aurora, ["uRainbow"] = f.Rainbow, ["uFlash"] = f.Flash * f.Flash, ["uMoon"] = f.IsNight ? 1f : 0f, ["uBand"] = band,
            ["uSun"] = new[] { (float)f.Sun.X, (float)f.Sun.Y },
            ["uZenith"] = f.Tones.Zenith.ToArray(), ["uMid"] = f.Tones.Mid.ToArray(), ["uHorizon"] = f.Tones.Horizon.ToArray(),
            ["uGlow"] = f.Tones.Glow.ToArray(), ["uLit"] = f.Tones.Lit.ToArray(), ["uShade"] = f.Tones.Shade.ToArray(),
        };
        using var shader = Effect!.ToShader(false, uniforms);
        using var paint = new SKPaint { Shader = shader, BlendMode = SKBlendMode.Src };
        _buffer.Canvas.DrawRect(0, 0, bufferSize.Width, bufferSize.Height, paint);
        _buffer.Canvas.Flush();
        using var image = _buffer.Snapshot();
        canvas.DrawImage(image, new SKRect(0, 0, f.Width, f.Visible), smooth);
    }

    /// <summary>
    /// The app redraws far more often than the clouds move, so a layer painted without a GPU is kept. A slow machine also
    /// keeps it for a few times as long as it took to paint, which leaves most of the processor to the app.
    /// </summary>
    private SKImage SoftwareLayer(SkyFrame f, int layer, float band, SKSizeI size, float fullHeight)
    {
        var kept = _kept[layer]; var now = Environment.TickCount64;
        var look = f with { Word = "", WordAge = 1, WordArea = default, BoltSeed = 0, Strip = 0 };
        if (kept is not null && kept.Size == size && ((kept.Look == look && kept.Band == band) || (!IsExact && now < kept.Until && kept.Look.Flash == look.Flash))) return kept.Image;
        var image = SkySoftware.Paint(f, layer, band, size.Width, size.Height, fullHeight);
        kept?.Image.Dispose();
        _kept[layer] = new(look, band, size, image, Environment.TickCount64 + Math.Min(1000, (Environment.TickCount64 - now) * 3));
        return image;
    }

    private sealed record KeptLayer(SkyFrame Look, float Band, SKSizeI Size, SKImage Image, long Until);

    private static (string[] Lines, float Size, float Left, float Baseline) LayoutWord(SkyFrame f)
    {
        var area = f.WordArea.Width > 0 ? f.WordArea : new Avalonia.Rect(0, 0, f.Width, f.Height * .6);
        if (f.Word.Length == 0) return ([], 0, 0, 0);
        using var font = new SKFont(Display.Value, 100);
        var lines = f.IsHero && area.Height > area.Width * .62 ? f.Word.Split(' ') : [f.Word];
        var widest = lines.Max(line => Measure(font, line));
        var size = Math.Min(100 * (float)area.Width / widest, (float)area.Height / (lines.Length * .92f));
        if (!f.IsHero) return (lines, size, (float)area.X, (float)area.Bottom - size * .2f);
        var block = size * .92f * lines.Length;
        return (lines, size, (float)area.Center.X, (float)(area.Y + (area.Height - block) / 2) + block - size * .16f);
    }

    private static void DrawWord(SKCanvas canvas, SkyFrame f, string[] lines, float size, float left, float baseline)
    {
        if (lines.Length == 0) return;
        var age = 1 - MathF.Pow(1 - f.WordAge, 3);
        using var font = new SKFont(Display.Value, size) { Edging = SKFontEdging.Antialias, Subpixel = true };
        var bottom = Vec3.Hex(0xFFFFFF).To(f.Tones.Glow, .28f).To(f.Tones.Lit, f.Gloom * .5f);
        for (var i = 0; i < lines.Length; i++)
        {
            var y = baseline - (lines.Length - 1 - i) * size * .92f + (1 - age) * size * .35f;
            using var fill = new SKPaint
            {
                IsAntialias = true,
                Shader = SKShader.CreateLinearGradient(new SKPoint(0, y - size * .75f), new SKPoint(0, y + size * .1f), [SKColors.White.WithAlpha((byte)(255 * age)), Tone(bottom, age)], SKShaderTileMode.Clamp),
            };
            using var shadow = new SKPaint { IsAntialias = true, Color = Tone(f.Tones.Shade, .6f * age), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, size * .08f) };
            var x = f.IsHero ? left - Measure(font, lines[i]) / 2 : left;
            canvas.DrawText(lines[i], x + size * .02f, y + size * .05f, font, shadow);
            canvas.DrawText(lines[i], x, y, font, fill);
        }
    }

    private static float Hash(int n) { var v = MathF.Sin(n * 127.1f + 311.7f) * 43758.547f; return v - MathF.Floor(v); }

    /// <summary>Stars are sharp, so they are drawn at full size over the soft sky, and hidden by hand where a cloud is.</summary>
    private static void DrawStars(SKCanvas canvas, SkyFrame f)
    {
        if (f.Stars < .01f) return;
        using var paint = new SKPaint { IsAntialias = true };
        var count = (int)Math.Clamp(f.Width * f.Height / 5200, 60, 420); var sun = new SKPoint((float)f.Sun.X * f.Width, (float)f.Sun.Y * f.Height);
        for (var i = 0; i < count; i++)
        {
            var x = Hash(i * 5 + 1) * f.Width; var down = MathF.Pow(Hash(i * 5 + 2), 1.4f); var y = down * f.Height;
            if (y > f.Visible || SKPoint.Distance(new SKPoint(x, y), sun) < f.Height * .07f) continue;
            var size = MathF.Pow(Hash(i * 5 + 3), 5); var twinkle = .7f + .3f * MathF.Sin(f.Time * (.8f + Hash(i) * 2.4f) + i);
            var alpha = f.Stars * twinkle * (1 - down * .85f) * (.45f + .55f * size) * (1 - f.Fog * .8f) * (1 - SkySoftware.FarCloud(f, x / f.Height, down));
            if (alpha < .03f) continue;
            paint.Color = Tone(new Vec3(.94f, .95f, 1).To(new Vec3(1, .9f, .74f), Hash(i * 5 + 4) > .8f ? 1 : 0), Math.Min(1, alpha));
            canvas.DrawCircle(x, y, .65f + size * 1.5f, paint);
        }
    }

    private static void DrawRain(SKCanvas canvas, SkyFrame f)
    {
        if (f.Rain < .02f) return;
        var count = (int)(f.Width * f.Visible / 2600 * f.Rain);
        var slant = f.Wind * .38f;
        using var paint = new SKPaint { IsAntialias = true, StrokeCap = SKStrokeCap.Round };
        for (var depth = 0; depth < 2; depth++)
        {
            using var path = new SKPath();
            for (var i = depth; i < count; i += 2)
            {
                var near = depth == 0 ? .55f : 1f;
                var length = (14 + 22 * f.Rain) * near;
                var y = (Hash(i * 3 + 1) + f.Time * (.9f + Hash(i) * .35f) * near * 1.5f) % 1.15f * (f.Visible + 60) - 50;
                var x = Hash(i * 3 + 2) * (f.Width + f.Visible * slant) - y * slant;
                path.MoveTo(x, y); path.LineTo(x - length * slant, y + length);
            }
            paint.StrokeWidth = depth == 0 ? 1f : 1.7f;
            paint.Color = Tone(Vec3.Hex(0xFFFFFF).To(f.Tones.Lit, .3f), depth == 0 ? .28f : .5f);
            paint.Style = SKPaintStyle.Stroke;
            canvas.DrawPath(path, paint);
        }
    }

    private static void DrawSnow(SKCanvas canvas, SkyFrame f)
    {
        if (f.Snow < .02f) return;
        var count = (int)(f.Width * f.Visible / 3200 * f.Snow);
        using var paint = new SKPaint { IsAntialias = true };
        for (var i = 0; i < count; i++)
        {
            var near = .35f + Hash(i) * .65f;
            var y = (Hash(i * 3 + 1) + f.Time * .075f * near * (1 + f.Snow)) % 1.1f * (f.Visible + 20) - 12;
            var x = (Hash(i * 3 + 2) + f.Time * f.Wind * .12f * near + MathF.Sin(f.Time * .7f + i) * .008f) % 1.05f * f.Width;
            paint.Color = SKColors.White.WithAlpha((byte)(90 + near * 150));
            canvas.DrawCircle(x, y, 1.1f + near * 2.6f, paint);
        }
    }

    private static void DrawBolt(SKCanvas canvas, SkyFrame f)
    {
        var random = new Random(f.BoltSeed);
        var x = f.Width * (.15f + random.NextSingle() * .7f); var y = 0f;
        using var path = new SKPath(); path.MoveTo(x, y);
        var end = f.Height * (.55f + random.NextSingle() * .3f);
        while (y < end)
        {
            y += f.Height * (.02f + random.NextSingle() * .045f); x += (random.NextSingle() - .5f) * f.Height * .075f;
            path.LineTo(x, y);
            if (random.NextDouble() > .28) continue;
            var (bx, by) = (x, y); var way = random.Next(2) * 2 - 1;
            for (var i = 0; i < 4; i++) { bx += way * random.NextSingle() * f.Height * .05f; by += f.Height * .025f; path.LineTo(bx, by); }
            path.MoveTo(x, y);
        }
        using var glow = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 14, Color = new SKColor(0xC9, 0xD6, 0xFF, (byte)(150 * f.Flash)), MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 12) };
        using var core = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 3, StrokeJoin = SKStrokeJoin.Round, Color = SKColors.White.WithAlpha((byte)(255 * f.Flash)) };
        canvas.DrawPath(path, glow); canvas.DrawPath(path, core);
    }
}
