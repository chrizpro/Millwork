using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Switchback;

public readonly record struct Peak(double X, double Y, double Height, double Radius);

/// <summary>
/// A made-up piece of country. Its height is a sum of peaks and some noise, and everything the app draws comes from it:
/// the contour lines, the shade, the walk and the profile of the walk, which therefore always agree.
/// </summary>
public sealed class Terrain
{
    public const double Tall = 1.3; // The map is 1 wide and this tall.
    private readonly Peak[] _peaks;
    private readonly int _seed;
    private readonly double _low, _high;
    private readonly (double Min, double Max) _raw;

    public Terrain(int seed, double low, double high, Point[] way, params Peak[] peaks)
    {
        _seed = seed; _peaks = peaks; _low = low; _high = high;
        var min = double.MaxValue; var max = double.MinValue;
        for (var y = 0.0; y <= Tall; y += .02) for (var x = 0.0; x <= 1; x += .02) { var h = Raw(x, y); min = Math.Min(min, h); max = Math.Max(max, h); }
        _raw = (min, max); Way = Smooth(way);
        var length = new double[Way.Length]; for (var i = 1; i < Way.Length; i++) length[i] = length[i - 1] + Distance(Way[i - 1], Way[i]);
        Along = [.. length.Select(l => l / length[^1])];
        Profile = [.. Enumerable.Range(0, 121).Select(i => { var p = At(i / 120d); return Math.Round(Height(p.X, p.Y)); })];
    }

    public Point[] Way { get; }
    private double[] Along { get; }
    /// <summary>The height of the walk in meters, at 121 places from start to end.</summary>
    public IReadOnlyList<double> Profile { get; }
    public double Climb { get { var up = 0d; for (var i = 1; i < Profile.Count; i++) up += Math.Max(0, Profile[i] - Profile[i - 1]); return up; } }

    private static double Distance(Point a, Point b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
    /// <summary>A place on the walk, from 0 at the start to 1 at the end.</summary>
    public Point At(double part)
    {
        var i = Array.BinarySearch(Along, Math.Clamp(part, 0, 1)); if (i >= 0) return Way[i]; i = Math.Clamp(~i, 1, Way.Length - 1);
        var t = (part - Along[i - 1]) / Math.Max(1e-9, Along[i] - Along[i - 1]); return Way[i - 1] + (Way[i] - Way[i - 1]) * t;
    }

    public double Height(double x, double y) => _low + (Raw(x, y) - _raw.Min) / (_raw.Max - _raw.Min) * (_high - _low);
    private double Raw(double x, double y)
    {
        // Ground that wanders a little, so that no hill is a perfect cone.
        var wx = x + (Noise(x * 3 + 7, y * 3) - .5) * .13; var wy = y + (Noise(x * 3, y * 3 + 19) - .5) * .13; var h = 0d;
        foreach (var p in _peaks) { var d = ((wx - p.X) * (wx - p.X) + (wy - p.Y) * (wy - p.Y)) / (p.Radius * p.Radius); h += p.Height / (1 + d * 1.6); }
        return h + (Noise(x * 5, y * 5) - .5) * .16 + (Noise(x * 12, y * 12) - .5) * .045;
    }
    private double Noise(double x, double y)
    {
        var (ix, iy) = ((int)Math.Floor(x), (int)Math.Floor(y)); var (fx, fy) = (x - ix, y - iy); fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        double Dice(int a, int b) { unchecked { var n = (uint)(a * 374761393 + b * 668265263 + _seed * 1274126177); n = (n ^ (n >> 13)) * 1274126177; return ((n ^ (n >> 16)) & 0xffff) / 65535d; } }
        return (Dice(ix, iy) * (1 - fx) + Dice(ix + 1, iy) * fx) * (1 - fy) + (Dice(ix, iy + 1) * (1 - fx) + Dice(ix + 1, iy + 1) * fx) * fy;
    }

    private static Point[] Smooth(Point[] p)
    {
        var path = new List<Point>();
        for (var i = 0; i < p.Length - 1; i++)
        {
            var (a, b, c, d) = (p[Math.Max(0, i - 1)], p[i], p[i + 1], p[Math.Min(p.Length - 1, i + 2)]);
            for (var s = 0; s < 14; s++) { var t = s / 14d; double F(double w, double x, double y, double z) => .5 * (2 * x + (y - w) * t + (2 * w - 5 * x + 4 * y - z) * t * t + (3 * x - w - 3 * y + z) * t * t * t); path.Add(new Point(F(a.X, b.X, c.X, d.X), F(a.Y, b.Y, c.Y, d.Y))); }
        }
        path.Add(p[^1]); return [.. path];
    }

    private const int Across = 110;
    private double[,]? _grid;
    private double[,] Grid { get { if (_grid is not null) return _grid; var rows = (int)(Across * Tall); _grid = new double[Across + 1, rows + 1]; for (var x = 0; x <= Across; x++) for (var y = 0; y <= rows; y++) _grid[x, y] = Height(x / (double)Across, y / (double)Across); return _grid; } }

    private (StreamGeometry Thin, StreamGeometry Thick)? _lines;
    /// <summary>The contour lines in units of a map 1000 wide. Every fifth is a thick one.</summary>
    public (StreamGeometry Thin, StreamGeometry Thick) Lines
    {
        get
        {
            if (_lines is { } known) return known;
            var step = (_high - _low) switch { > 1200 => 50d, > 600 => 25, _ => 10 }; var thin = new StreamGeometry(); var thick = new StreamGeometry();
            using (var a = thin.Open()) using (var b = thick.Open())
                for (var level = Math.Ceiling(_low / step) * step; level < _high; level += step) Trace(Math.Abs(level / step % 5) < .01 ? b : a, level);
            return (_lines = (thin, thick)).Value;
        }
    }

    // Marching squares. The pieces of one line are joined, so that it is drawn as one and has no gaps.
    private void Trace(StreamGeometryContext pen, double level)
    {
        var g = Grid; var rows = g.GetLength(1) - 1; const double unit = 1000d / Across; var ends = new Dictionary<(int, int, bool), List<(int, int, bool)>>(); var place = new Dictionary<(int, int, bool), Point>();
        (int, int, bool) Cut(int x, int y, bool down)
        {
            var key = (x, y, down); if (!place.ContainsKey(key)) { var (from, to) = (g[x, y], down ? g[x, y + 1] : g[x + 1, y]); var t = (level - from) / (to - from); place[key] = new Point((x + (down ? 0 : t)) * unit, (y + (down ? t : 0)) * unit); }
            return key;
        }
        void Join((int, int, bool) a, (int, int, bool) b) { (ends.TryGetValue(a, out var l) ? l : ends[a] = []).Add(b); (ends.TryGetValue(b, out var m) ? m : ends[b] = []).Add(a); }
        for (var x = 0; x < Across; x++) for (var y = 0; y < rows; y++)
        {
            var hit = new List<(int, int, bool)>(4); bool Over(int cx, int cy) => g[cx, cy] >= level; var (a, b, c, d) = (Over(x, y), Over(x + 1, y), Over(x + 1, y + 1), Over(x, y + 1));
            if (a != b) hit.Add(Cut(x, y, false)); if (b != c) hit.Add(Cut(x + 1, y, true)); if (c != d) hit.Add(Cut(x, y + 1, false)); if (d != a) hit.Add(Cut(x, y, true));
            if (hit.Count >= 2) Join(hit[0], hit[1]); if (hit.Count == 4) Join(hit[2], hit[3]);
        }
        while (ends.Count > 0)
        {
            var start = ends.FirstOrDefault(e => e.Value.Count == 1).Key; if (!ends.ContainsKey(start)) start = ends.Keys.First();
            pen.BeginFigure(place[start], false); var at = start;
            while (ends.TryGetValue(at, out var next) && next.Count > 0) { var to = next[0]; next.RemoveAt(0); if (next.Count == 0) ends.Remove(at); if (ends.TryGetValue(to, out var back)) { back.Remove(at); if (back.Count == 0) ends.Remove(to); } pen.LineTo(place[to]); at = to; }
            pen.EndFigure(false);
        }
    }

    private WriteableBitmap? _ground;
    /// <summary>The color of the ground by height, with light from the north-west.</summary>
    public WriteableBitmap Ground
    {
        get
        {
            if (_ground is not null) return _ground;
            const int wide = 260; var tall = (int)(wide * Tall); _ground = new WriteableBitmap(new PixelSize(wide, tall), new Vector(96, 96), PixelFormat.Rgba8888, AlphaFormat.Opaque);
            Color[] ramp = [Color.Parse("#BFD8B4"), Color.Parse("#D3E3BD"), Color.Parse("#E6E8C4"), Color.Parse("#EBDDB4"), Color.Parse("#DFC7A0"), Color.Parse("#E4D9CB"), Color.Parse("#FAFAF8")];
            using var pixels = _ground.Lock(); var row = new byte[pixels.RowBytes];
            for (var y = 0; y < tall; y++)
            {
                for (var x = 0; x < wide; x++)
                {
                    double px = x / (double)wide, py = y / (double)wide, h = Height(px, py), part = Math.Clamp((h - _low) / (_high - _low), 0, .999) * (ramp.Length - 1);
                    var (from, to, t) = (ramp[(int)part], ramp[(int)part + 1], part % 1); const double e = .006; var slope = (Raw(px + e, py + e) - Raw(px - e, py - e)) / e; var light = 1 + Math.Clamp(slope * .055, -.17, .1);
                    byte Mix(byte a, byte b) => (byte)Math.Clamp((a + (b - a) * t) * light, 0, 255);
                    row[x * 4] = Mix(from.R, to.R); row[x * 4 + 1] = Mix(from.G, to.G); row[x * 4 + 2] = Mix(from.B, to.B); row[x * 4 + 3] = 255;
                }
                System.Runtime.InteropServices.Marshal.Copy(row, 0, pixels.Address + y * pixels.RowBytes, pixels.RowBytes);
            }
            return _ground;
        }
    }
}
