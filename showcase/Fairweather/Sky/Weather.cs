using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Fairweather.Sky;

/// <summary>What the sky is asked to do. Every page edits this one object; the sky eases toward it.</summary>
public sealed partial class Weather : ObservableObject
{
    public static Weather Current { get; } = new();

    [ObservableProperty] private double _hour = 17.4;
    [ObservableProperty] private double _cloud = 0.42;
    [ObservableProperty] private double _rain;
    [ObservableProperty] private double _snow;
    [ObservableProperty] private double _wind = 0.35;
    [ObservableProperty] private double _thunder;
    [ObservableProperty] private double _fog;
    [ObservableProperty] private double _aurora;
    [ObservableProperty] private double _rainbow;
    /// <summary>Paint for the light near the sun, or null for the sun's own color.</summary>
    [ObservableProperty] private Color? _sunset;
    [ObservableProperty] private string _name = "Golden hour";
    [ObservableProperty] private Mood _mood = Mood.Golden;
    [ObservableProperty] private bool _isPaused;
    [ObservableProperty] private SkyDetail _detail = SkyDetail.Balanced;

    /// <summary>Raised for a lightning strike that somebody asked for.</summary>
    public event EventHandler? Struck;
    public void Strike() => Struck?.Invoke(this, EventArgs.Empty);

    partial void OnHourChanged(double value) => Describe();
    partial void OnCloudChanged(double value) => Describe();
    partial void OnRainChanged(double value) => Describe();
    partial void OnSnowChanged(double value) => Describe();
    partial void OnWindChanged(double value) => Describe();
    partial void OnThunderChanged(double value) => Describe();
    partial void OnFogChanged(double value) => Describe();
    partial void OnAuroraChanged(double value) => Describe();
    partial void OnRainbowChanged(double value) => Describe();

    private bool _batch;

    private void Describe()
    {
        if (_batch) return;
        Mood = Gloom > 0.62 && Hour is > 5 and < 20.5 ? Mood.Storm : Hour switch
        {
            < 5 or >= 20.5 => Mood.Night,
            < 8 => Mood.Dawn,
            < 16.25 => Mood.Day,
            < 18.75 => Mood.Golden,
            _ => Mood.Dusk,
        };
        Name = this switch
        {
            { Thunder: > 0.45 } => "Thunder",
            { Snow: > 0.7 } => "Blizzard",
            { Snow: > 0.2 } => "Snowfall",
            { Rainbow: > 0.45 } => "Rainbow",
            { Rain: > 0.65 } => "Downpour",
            { Rain: > 0.12 } => "Drizzle",
            { Fog: > 0.5 } => "Pea soup",
            { Aurora: > 0.35 } => "Northern lights",
            { Wind: > 0.8 } => "Hold your hat",
            { Cloud: > 0.8 } => "Overcast",
            _ => Mood switch
            {
                Mood.Night => "Starlight", Mood.Dawn => "First light", Mood.Golden => "Golden hour", Mood.Dusk => "Dusk",
                _ => Cloud < 0.2 ? "Blue sky" : "Fair",
            },
        };
    }

    /// <summary>How dark the clouds are, from 0 to 1.</summary>
    public double Gloom => GloomOf(Cloud, Rain, Snow, Thunder, Rainbow);

    public static double GloomOf(double cloud, double rain, double snow, double thunder, double rainbow) =>
        Math.Clamp(cloud * 0.42 + rain * 0.5 + snow * 0.2 + thunder * 0.55 - 0.12 - rainbow * 0.5, 0, 1);

    public WeatherRecipe Capture(string name) => new(name, Hour, Cloud, Rain, Snow, Wind, Thunder, Fog, Aurora, Rainbow, Sunset);

    public void Apply(WeatherRecipe recipe)
    {
        _batch = true;
        (Hour, Cloud, Rain, Snow, Wind) = (recipe.Hour, recipe.Cloud, recipe.Rain, recipe.Snow, recipe.Wind);
        (Thunder, Fog, Aurora, Rainbow, Sunset) = (recipe.Thunder, recipe.Fog, recipe.Aurora, recipe.Rainbow, recipe.Sunset);
        _batch = false;
        Describe();
        if (recipe.Thunder > 0.45) Strike();
    }
}

public enum Mood { Night, Dawn, Day, Golden, Dusk, Storm }

public enum SkyDetail { Light, Balanced, Full }

public sealed record WeatherRecipe(string Name, double Hour, double Cloud = 0.35, double Rain = 0, double Snow = 0, double Wind = 0.3,
    double Thunder = 0, double Fog = 0, double Aurora = 0, double Rainbow = 0, Color? Sunset = null)
{
    public static IReadOnlyList<WeatherRecipe> House { get; } =
    [
        new("Golden hour", 17.4, 0.42, Wind: 0.35),
        new("Blue sky", 12, 0.12, Wind: 0.2),
        new("Drizzle", 10.5, 0.72, Rain: 0.32, Wind: 0.4),
        new("Thunder", 15, 0.86, Rain: 0.8, Wind: 0.7, Thunder: 0.9),
        new("Snowfall", 9, 0.6, Snow: 0.55, Wind: 0.25),
        new("Rainbow", 14.5, 0.45, Rain: 0.14, Rainbow: 0.95),
        new("Pea soup", 7, 0.55, Fog: 0.95, Wind: 0.12),
        new("Northern lights", 23, 0.14, Aurora: 0.95, Wind: 0.15),
        new("Dusk", 19.6, 0.38, Wind: 0.3),
        new("Hold your hat", 11, 0.55, Wind: 1),
    ];

    public static WeatherRecipe Random()
    {
        var r = System.Random.Shared;
        double Maybe(double chance) => r.NextDouble() < chance ? r.NextDouble() : 0;
        return new("Surprise", r.NextDouble() * 24, r.NextDouble(), Maybe(.4), Maybe(.25), r.NextDouble(), Maybe(.25), Maybe(.25), Maybe(.35), Maybe(.25),
            r.NextDouble() < .35 ? HsvColor.ToRgb(r.NextDouble() * 360, .7, 1) : null);
    }
}
