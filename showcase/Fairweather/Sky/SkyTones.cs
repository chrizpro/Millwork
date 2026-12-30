using Avalonia.Media;

namespace Fairweather.Sky;

/// <summary>The colors of the sky itself at any hour, before the weather darkens them.</summary>
public readonly record struct SkyTones(Vec3 Zenith, Vec3 Mid, Vec3 Horizon, Vec3 Glow, Vec3 Lit, Vec3 Shade)
{
    private static readonly (double Hour, SkyTones Tones)[] Keys =
    [
        (0, From(0x070B24, 0x101A45, 0x24306B, 0x8E9BE0, 0x5A6AA8, 0x141B40)),
        (4.6, From(0x0E1337, 0x26285F, 0x5B4A8A, 0xA88FD8, 0x8078B4, 0x221F4E)),
        (6.2, From(0x3B4C93, 0xB588BC, 0xFFC2A0, 0xFFB58A, 0xFFE3DC, 0x9A7FB2)),
        (8, From(0x3B7BCB, 0x86B9EA, 0xFFE6CC, 0xFFE2A8, 0xFFFFFF, 0xA5BBDD)),
        (12, From(0x1765C4, 0x4D9DE6, 0xBFE6F8, 0xFFF3C4, 0xFFFFFF, 0x9DBBDD)),
        (15.8, From(0x2069C0, 0x6BA9E2, 0xE2ECE6, 0xFFE9AE, 0xFFFFFF, 0xA3B6D6)),
        (17.4, From(0x35509F, 0xC77FA0, 0xFFB46B, 0xFFA24D, 0xFFE2C2, 0x935F96)),
        (18.6, From(0x2B2F75, 0xA84E83, 0xFF7E55, 0xFF7C46, 0xFFB89E, 0x5F3D7C)),
        (19.8, From(0x171A4C, 0x52377E, 0xD9638A, 0xFF7F93, 0xC285B0, 0x30275E)),
        (21.2, From(0x0A0F2E, 0x1B2154, 0x47417F, 0x94A0E8, 0x666FAE, 0x171C44)),
        (24, From(0x070B24, 0x101A45, 0x24306B, 0x8E9BE0, 0x5A6AA8, 0x141B40)),
    ];

    private static SkyTones From(uint a, uint b, uint c, uint d, uint e, uint f) => new(Vec3.Hex(a), Vec3.Hex(b), Vec3.Hex(c), Vec3.Hex(d), Vec3.Hex(e), Vec3.Hex(f));

    public static SkyTones At(double hour, double gloom, Color? sunset)
    {
        hour = ((hour % 24) + 24) % 24;
        var i = 1;
        while (Keys[i].Hour < hour) i++;
        var (from, to) = (Keys[i - 1], Keys[i]);
        var t = (float)((hour - from.Hour) / (to.Hour - from.Hour));
        var a = from.Tones; var b = to.Tones;
        var tones = new SkyTones(a.Zenith.To(b.Zenith, t), a.Mid.To(b.Mid, t), a.Horizon.To(b.Horizon, t), a.Glow.To(b.Glow, t), a.Lit.To(b.Lit, t), a.Shade.To(b.Shade, t));
        if (sunset is { } paint)
        {
            var p = new Vec3(paint.R / 255f, paint.G / 255f, paint.B / 255f);
            tones = tones with { Horizon = tones.Horizon.To(p, .72f), Glow = tones.Glow.To(p, .8f), Mid = tones.Mid.To(p, .32f), Lit = tones.Lit.To(p, .22f) };
        }
        var g = (float)gloom;
        var night = tones.Zenith.Luma < .08f ? .55f : 1f;
        return new(tones.Zenith.To(Vec3.Hex(0x27303F) * night, g * .9f), tones.Mid.To(Vec3.Hex(0x4A586B) * night, g * .88f), tones.Horizon.To(Vec3.Hex(0x8492A3) * night, g * .8f),
            tones.Glow, tones.Lit.To(Vec3.Hex(0x9AA7B8) * night, g * .85f), tones.Shade.To(Vec3.Hex(0x2C3544) * night, g * .92f));
    }
}

public readonly record struct Vec3(float X, float Y, float Z)
{
    public static Vec3 Hex(uint rgb) => new((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
    public Vec3 To(Vec3 other, float t) => new(X + (other.X - X) * t, Y + (other.Y - Y) * t, Z + (other.Z - Z) * t);
    public static Vec3 operator *(Vec3 v, float k) => new(v.X * k, v.Y * k, v.Z * k);
    public float Luma => X * .2126f + Y * .7152f + Z * .0722f;
    public float[] ToArray() => [X, Y, Z];
}
