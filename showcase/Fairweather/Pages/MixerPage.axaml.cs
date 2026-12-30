using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Sky;

namespace Fairweather.Pages;

/// <summary>Spaces the wind the way the Beaufort scale does: small numbers get most of the track.</summary>
public sealed class BeaufortScale : ISliderScale
{
    public double ToPosition(double value, double minimum, double maximum) => Math.Pow((value - minimum) / (maximum - minimum), 1 / 1.6);
    public double FromPosition(double position, double minimum, double maximum) => minimum + Math.Pow(position, 1.6) * (maximum - minimum);

    private static readonly string[] Names = ["calm", "light air", "light breeze", "gentle breeze", "moderate breeze", "fresh breeze", "strong breeze", "near gale", "gale", "strong gale", "storm", "violent storm", "hurricane"];
    public static string Describe(double value) { var force = (int)Math.Round(value * 12); return $"Force {force}, {Names[force]}"; }
}

public partial class MixerPage : SkyPage
{
    private static readonly Color[] SunsetPaints = [Color.Parse("#FF6B4A"), Color.Parse("#FF3D8B"), Color.Parse("#9B5CFF"), Color.Parse("#36D6B0"), Color.Parse("#FFC629"), Color.Parse("#4AA8FF")];
    private readonly Weather _weather = Weather.Current;
    private readonly ObservableCollection<Ingredient> _pantry = [.. Records.Pantry.Skip(3)], _pot = [.. Records.Pantry.Take(3)];
    private readonly ChartSeries _house = new() { Label = "Yesterday" }, _yours = new() { Label = "Today" };
    private bool _syncing;

    public MixerPage()
    {
        DataContext = _weather;
        InitializeComponent();

        static string Percent(double value) => $"{value * 100:0}%";
        Cloud.ValueTextFormatter = Rain.ValueTextFormatter = Percent;
        foreach (var (at, name) in new[] { (0d, "None"), (.25, "Flurry"), (.55, "Fall"), (1d, "Blizzard") }) Snow.Marks.Add(new SliderMark(at, name));
        Snow.ValueTextFormatter = value => Snow.Marks.MinBy(m => Math.Abs(m.Value - value))!.Label!;
        Wind.Mapping = new BeaufortScale(); Wind.ValueTextFormatter = BeaufortScale.Describe;
        foreach (var at in new[] { 0, .25, .5, .75, 1 }) Wind.Marks.Add(new SliderMark(at));
        Temper.ValueTextFormatter = value => value switch { > .6 => "Operatic", > .15 => "Restless", < -.6 => "Asleep", < -.15 => "Drowsy", _ => "Even" };
        Temper.ValueChanged += (_, e) => { if (_syncing) return; _weather.Thunder = Math.Max(0, e.NewValue); _weather.Fog = Math.Max(0, -e.NewValue); };
        Drop.Mapping = new LogarithmicSliderScale(); Drop.ValueTextFormatter = value => $"{value:0.0} mm";
        foreach (var (at, name) in new[] { (.1, "Mist"), (1d, "Rain"), (10d, "Bucket") }) Drop.Marks.Add(new SliderMark(at, name));
        Clear.ValueTextFormatter = Percent;
        Clear.ValueChanged += (_, e) => { if (!_syncing) _weather.Fog = 1 - e.NewValue; };
        Hours.ValueTextFormatter = Controls.Convert.ClockText;

        _house.Brush = Themes.Wardrobe.Current.Brush("SkyTeal"); _yours.Brush = Themes.Wardrobe.Current.Brush("KitBrushPrimary");
        Shape.Labels = ["Cloud", "Rain", "Snow", "Wind", "Thunder", "Fog"];
        Shape.Series = [_house, _yours]; Shape.Minimum = 0; Shape.Maximum = 1;

        Paint.Palette = SunsetPaints; Paint.Color = SunsetPaints[0];
        Paint.CanSelectColor = color => HsvOf(color).S > .18;
        Paint.PropertyChanged += (_, e) => { if (e.Property == ColorField.ColorProperty && !_syncing) { _weather.Sunset = Paint.Color; Natural.IsChecked = false; } };
        foreach (var color in SunsetPaints)
        {
            var dab = new AvaloniaControls.Kit.Controls.Button { Width = 40, Height = 40, MinWidth = 40, Padding = default, CornerRadius = new CornerRadius(20), Background = new SolidColorBrush(color), RippleBrush = Brushes.White };
            Avalonia.Automation.AutomationProperties.SetName(dab, $"Use {ColorPicker.ToHex(color, false)}");
            dab.Click += (_, _) => { Paint.Color = color; _weather.Sunset = color; if (_weather.Hour is < 16 or > 19.5) _weather.Hour = 18; };
            Paints.Children.Add(dab);
        }
        Natural.IsCheckedChanged += (_, _) => { if (!_syncing) _weather.Sunset = Natural.IsChecked == true ? null : Paint.Color; };

        Pot.SourceItems = _pantry; Pot.TargetItems = _pot; Pot.ItemTextSelector = item => ((Ingredient)item).Name;
        Pot.Moved += (_, _) => Taste(); Taste();

        Everything.IsChecked = null;
        Everything.Click += (_, _) => { foreach (var box in Trims) box.IsChecked = Everything.IsChecked == true; Everything.IsChecked = Trims.All(b => b.IsChecked == true); };
        foreach (var box in Trims) box.IsCheckedChanged += (_, _) => Everything.IsChecked = Trims.All(b => b.IsChecked == true) ? true : Trims.Any(b => b.IsChecked == true) ? null : false;
        Detail.SelectedIndex = (int)_weather.Detail;
        Detail.SelectionCommitted += (_, e) => _weather.Detail = (SkyDetail)e.Index;

        RecipeName.Submitted += (_, _) => Bottle(); Save.Click += (_, _) => Bottle();
        AddSaved(new WeatherRecipe("Sunday, slowly", 9.4, .3, Wind: .12)); AddSaved(new WeatherRecipe("The big one", 16.4, .95, Rain: .9, Thunder: 1, Wind: .9)); AddSaved(new WeatherRecipe("Violet hour", 18.6, .5, Sunset: SunsetPaints[2]));
        Undo.Click += (_, _) => Shell.Current?.Release(House);
        _weather.PropertyChanged += Follow;
        Follow(null, new PropertyChangedEventArgs(null));
    }

    private IEnumerable<AvaloniaControls.Kit.Controls.CheckBox> Trims => Trimmings.Children.OfType<AvaloniaControls.Kit.Controls.CheckBox>();
    private WeatherRecipe House => WeatherRecipe.House.FirstOrDefault(r => r.Name == _weather.Name) ?? WeatherRecipe.House[0];
    private static readonly WeatherRecipe Yesterday = new("Yesterday", 13, .85, Rain: .55, Wind: .7, Thunder: .3, Fog: .25);
    private static HsvColor HsvOf(Color color) => color.ToHsv();

    private void Follow(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(Weather.IsPaused) or nameof(Weather.Detail)) return;
        _syncing = true;
        Temper.Value = _weather.Thunder > 0 ? _weather.Thunder : -_weather.Fog;
        Clear.Value = 1 - _weather.Fog;
        Natural.IsChecked = _weather.Sunset is null;
        if (_weather.Sunset is { } paint) Paint.Color = paint;
        _syncing = false;
        _house.Values = Six(Yesterday); _yours.Values = Six(_weather.Capture(""));
        Before.First = new SkyStill { Recipe = Yesterday };
        // Rounded, so dragging a slider does not paint a picture for every pixel moved.
        var now = _weather.Capture("");
        Before.Second = new SkyStill { Recipe = now with { Hour = Math.Round(now.Hour * 2) / 2, Cloud = Math.Round(now.Cloud, 1), Rain = Math.Round(now.Rain, 1), Fog = Math.Round(now.Fog, 1), Wind = Math.Round(now.Wind, 1), Thunder = Math.Round(now.Thunder, 1), Snow = Math.Round(now.Snow, 1) } };
    }

    private static double[] Six(WeatherRecipe r) => [r.Cloud, r.Rain, r.Snow, r.Wind, r.Thunder, r.Fog];

    private void Taste() => Tasting.Text = _pot.Count switch
    {
        0 => "The pot is empty. That is called Tuesday.",
        1 => $"Just {_pot[0].Name.ToLowerInvariant()}. Bold.",
        > 6 => "That is soup.",
        _ => $"Mostly {_pot[0].Name.ToLowerInvariant()}, with a finish of {_pot[^1].Name.ToLowerInvariant()}.",
    };

    private void Bottle()
    {
        var name = RecipeName.Text?.Trim();
        if (string.IsNullOrEmpty(name)) { RecipeName.ErrorText = "Give it a name first, so it can be called back."; RecipeName.Focus(); return; }
        RecipeName.ErrorText = null;
        var chip = AddSaved(_weather.Capture(name)); RecipeName.Text = "";
        Shell.Current?.Say($"{name} is bottled.", actionText: "Pour it out", action: () => Saved.Children.Remove(chip));
    }

    private Chip AddSaved(WeatherRecipe recipe)
    {
        var chip = new Chip { Content = recipe.Name, Icon = new Glyph { Kind = "archive", Size = 15 }, IsClickable = true, IsRemovable = true, Size = ControlSize.Large, Margin = new Thickness(0, 0, 8, 8) };
        chip.Click += (_, _) => _weather.Apply(recipe);
        chip.Removed += (_, _) =>
        {
            var at = Saved.Children.IndexOf(chip); Saved.Children.Remove(chip);
            Shell.Current?.Say($"{recipe.Name} evaporated.", AlertSeverity.Info, "Undo", () => Saved.Children.Insert(Math.Clamp(at, 0, Saved.Children.Count), chip));
        };
        Saved.Children.Add(chip); return chip;
    }
}
