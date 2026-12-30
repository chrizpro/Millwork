using SkiaSharp;

namespace Fairweather.Sky;

/// <summary>
/// The same sky as sky.sksl, computed on the processor. Skia 2.88 ends the process if a runtime
/// shader is drawn without a GPU, so software rendering and still images come through here.
/// Keep the two in step.
/// </summary>
internal static class SkySoftware
{
    private static float Fract(float v) => v - MathF.Floor(v);
    private static float Clamp(float v) => v < 0 ? 0 : v > 1 ? 1 : v;
    private static float Mix(float a, float b, float t) => a + (b - a) * t;
    private static float Ramp(float a, float b, float x) { var t = Clamp((x - a) / (b - a)); return t * t * (3 - 2 * t); }

    private static float Hash(float x, float y)
    {
        float a = Fract(x * .1031f), b = Fract(y * .1031f), c = a;
        var d = a * (b + 33.33f) + b * (c + 33.33f) + c * (a + 33.33f);
        a += d; b += d; c += d;
        return Fract((a + b) * c);
    }

    private static float Noise(float x, float y)
    {
        float ix = MathF.Floor(x), iy = MathF.Floor(y), fx = x - ix, fy = y - iy;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        return Mix(Mix(Hash(ix, iy), Hash(ix + 1, iy), fx), Mix(Hash(ix, iy + 1), Hash(ix + 1, iy + 1), fx), fy);
    }

    private static float Puff(float x, float y)
    {
        var b = Noise(x, y) * .62f + Noise(x * 2.03f + 7.1f, y * 2.03f + 7.1f) * .28f;
        var c = 1 - MathF.Abs(Noise(x * 4.1f + 3.7f, y * 4.1f + 3.7f) * 2 - 1);
        var d = 1 - MathF.Abs(Noise(x * 8.3f + 11.3f, y * 8.3f + 11.3f) * 2 - 1);
        return b + c * .13f + d * .055f;
    }
    /// <summary>Lightens without clipping, so a bright sky keeps its hue around the sun.</summary>
    private static Vec3 Screen(Vec3 a, Vec3 b) => new(a.X + b.X * (1 - a.X), a.Y + b.Y * (1 - a.Y), a.Z + b.Z * (1 - a.Z));

    private static Vec3 Add(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    private static float HueChannel(float h) => Clamp(MathF.Abs(Fract(h) * 6 - 3) - 1);
    private static Vec3 Hue(float h) => new(HueChannel(h), HueChannel(h + .667f), HueChannel(h + .333f));

    private static Vec3 Curtain(float px, float y, float k, float time)
    {
        var x = px * (1.5f + k * .5f) + k * 4;
        var edge = .60f - k * .11f + .13f * MathF.Sin(x * 1.7f + time * .12f + k) + .08f * Noise(x * 2 - time * .1f, k);
        var rays = .55f + .45f * Noise(x * 16 + time * .25f, k * 7);
        var body = (1 - Ramp(edge - .02f, edge + .02f, y)) * Ramp(edge - .46f, edge, y);
        return new Vec3(.55f, .25f, .95f).To(new Vec3(.15f, .95f, .62f), Ramp(edge - .38f, edge - .02f, y)) * (body * rays);
    }

    /// <summary>How much of the far clouds covers one spot, from 0 to 1. <paramref name="x"/> and <paramref name="y"/> are fractions of the full height.</summary>
    public static float FarCloud(SkyFrame f, float x, float y)
    {
        var edge = 1.02f - f.Cloud * .80f;
        return Ramp(edge, edge + .20f, Puff(x * 1.5f + f.Drift * .55f, y * 2.15f + .2f)) * Ramp(-.25f, .30f, y + f.Cloud * .4f);
    }

    /// <summary>Fills premultiplied RGBA pixels for one layer. <paramref name="fullHeight"/> includes the part below the visible edge.</summary>
    public static byte[] Fill(SkyFrame f, int layer, float band, int width, int height, float fullHeight)
    {
        var pixels = new byte[width * height * 4];
        var aspect = width / fullHeight;
        float sunX = (float)f.Sun.X * aspect, sunY = (float)f.Sun.Y, flash = f.Flash * f.Flash;
        var t = f.Tones; var moon = f.IsNight;
        void Row(int row)
        {
            for (var column = 0; column < width; column++)
            {
                float fragX = column + .5f, fragY = row + .5f, v = fragY / fullHeight, px = fragX / fullHeight, py = v;
                float dx = sunX - px, dy = sunY - py, toSun = MathF.Sqrt(dx * dx + dy * dy), n = .055f / (toSun + .0001f), lx, ly;
                n *= Ramp(0, .12f, toSun); lx = dx * n; ly = dy * n;
                Vec3 c; float a = 1;
                if (layer == 0)
                {
                    c = t.Zenith.To(t.Mid, Ramp(0, .55f, v)).To(t.Horizon, Ramp(.4f, 1, v));
                    if (f.Aurora > .01f) c = Add(c, Add(Add(Curtain(px, v, 0, f.Time), Curtain(px, v, 1, f.Time)), Curtain(px, v, 2, f.Time)) * (f.Aurora * .75f));
                    c = Screen(c, t.Glow * ((MathF.Exp(-toSun * 4.2f) * .62f + MathF.Exp(-toSun * 1.5f) * .16f) * (1 - f.Gloom * .85f) * (moon ? .45f : 1)));
                    var disc = 1 - Ramp(.054f, .058f, toSun);
                    if (disc > 0)
                    {
                        float bx = px - sunX - .026f, by = py - sunY + .016f;
                        var bite = moon ? Ramp(.052f, .060f, MathF.Sqrt(bx * bx + by * by)) : 1;
                        var face = moon ? new Vec3(.97f, .95f, .88f) * (.88f + .12f * Noise(px * 60, py * 60)) : new Vec3(1, .985f, .92f);
                        c = c.To(face, disc * bite * (1 - f.Gloom * .9f));
                    }
                    if (f.Rainbow > .01f)
                    {
                        float rx = (px - aspect * .52f) * .82f, ry = py - 1.18f, ring = (MathF.Sqrt(rx * rx + ry * ry) - .80f) / .11f;
                        var arc = Ramp(0, .16f, ring) * (1 - Ramp(.84f, 1, ring));
                        if (arc > 0) c = c.To(Add(c * .45f, Hue(.80f - ring * .80f) * .75f), arc * f.Rainbow * .55f);
                    }
                    float qx = px * 1.5f + f.Drift * .55f, qy = py * 2.15f + .2f, d = Puff(qx, qy), edge = 1.02f - f.Cloud * .80f;
                    var dens = Ramp(edge, edge + .20f, d) * Ramp(-.25f, .30f, v + f.Cloud * .4f);
                    if (dens > 0)
                    {
                        var light = Clamp(.62f + (d - Puff(qx + lx * 2.6f, qy + ly * 3.4f)) * 5.2f);
                        var cloud = Add(t.Shade.To(t.Lit, light), t.Glow * (MathF.Exp(-toSun * 3.4f) * .35f * (1 - f.Gloom) * (1 - dens * .5f))); var h = (v - band + .13f) / .20f;
                        cloud = (cloud * (1 - .20f * MathF.Exp(-h * h))).To(c, .26f * (1 - f.Gloom));
                        c = c.To(cloud, dens * .92f);
                    }
                    if (f.Fog > .01f) c = c.To(t.Horizon.To(t.Lit, .35f), f.Fog * (.45f + .55f * Noise(px * 1.4f + f.Drift * .7f, py * 3)) * Ramp(-.1f, .9f, v));
                    if (flash > 0) c = Add(c, new Vec3(.55f, .60f, .80f) * (flash * (.35f + dens * .65f)));
                }
                else
                {
                    float qx = px * 1.15f + f.Drift * 1.25f + 31, qy = py * 2 + 5, g = (v - band) / .13f, gather = MathF.Exp(-g * g);
                    float d = Puff(qx, qy), edge = .92f - f.Cloud * .18f - gather * .26f;
                    var dens = Ramp(edge, edge + .15f, d) * Ramp(0, .25f, gather + f.Cloud * .55f);
                    var haze = f.Fog < .01f ? 0 : f.Fog * .62f * Noise(px * 1.1f + f.Drift * 1.6f, py * 2.4f + 4) * Ramp(.1f, .8f, v);
                    a = Clamp(dens * .96f + haze);
                    if (a <= 0) continue;
                    var light = Clamp(.70f + (d - Puff(qx + lx * 2.2f, qy + ly * 3)) * 4);
                    c = Add(t.Shade.To(t.Lit, light), t.Glow * (MathF.Exp(-toSun * 3) * .22f * (1 - f.Gloom)));
                    c = Add(c, new(flash * .35f, flash * .35f, flash * .35f));
                    c = new Vec3(Clamp(c.X), Clamp(c.Y), Clamp(c.Z)) * a;
                }
                var top = MathF.Floor(a * 255); var dither = layer == 0 ? (Hash(fragX, fragY) - .5f) * 3 : 0; var at = (row * width + column) * 4;
                pixels[at] = (byte)Math.Clamp(c.X * 255 + dither + .5f, 0, top); pixels[at + 1] = (byte)Math.Clamp(c.Y * 255 + dither + .5f, 0, top);
                pixels[at + 2] = (byte)Math.Clamp(c.Z * 255 + dither + .5f, 0, top); pixels[at + 3] = (byte)top;
            }
        }
        if (OperatingSystem.IsBrowser()) for (var row = 0; row < height; row++) Row(row);
        else Parallel.For(0, height, Row);
        return pixels;
    }

    public static SKImage Paint(SkyFrame f, int layer, float band, int width, int height, float fullHeight) =>
        SKImage.FromPixelCopy(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul), Fill(f, layer, band, width, height, fullHeight));
}
