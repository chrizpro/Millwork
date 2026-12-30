using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.Input;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Sky;

namespace Fairweather.Pages;

/// <summary>The sky itself, with just enough controls to be dangerous.</summary>
public partial class HomePage : UserControl
{
    private readonly Weather _weather = Weather.Current;

    public HomePage()
    {
        DataContext = _weather;
        InitializeComponent();
        foreach (var recipe in WeatherRecipe.House)
        {
            var chip = new Chip { Content = recipe.Name, Icon = new Glyph { Kind = Records.GlyphFor(recipe), Size = 16 }, IsSelectable = true, Variant = ChipVariant.Tonal, Tag = recipe.Name };
            chip.Click += (_, _) => { _weather.Apply(recipe); Mark(); };
            Recipes.Children.Add(chip);
        }
        Hour.ValueTextFormatter = Controls.Convert.ClockText;
        foreach (var (hour, name) in new[] { (0d, "Midnight"), (6d, "Dawn"), (12d, "Noon"), (18d, "Sundown"), (24d, "Midnight") }) Hour.Marks.Add(new SliderMark(hour, name));
        Surprise.Click += (_, _) => _weather.Apply(WeatherRecipe.Random());
        StrikeItem.Click += (_, _) => _weather.Strike();
        PauseItem.Click += (_, _) => _weather.IsPaused = !_weather.IsPaused;
        CancelItem.Click += (_, _) => Shell.Current?.Release(new WeatherRecipe("Nothing", 12, 0, Wind: 0));
        Send.Command = new RelayCommand(() => { _weather.Strike(); Shell.Current?.Say($"{_weather.Name} is over Bregmoor. They did not ask for it."); });
        _weather.PropertyChanged += (_, _) => Mark();
        LayoutUpdated += (_, _) => Measure();
        Mark();
    }

    /// <summary>Where the console begins, so the word can sit above it.</summary>
    public double ConsoleTop { get; private set; }

    private void Measure()
    {
        var top = Console.TranslatePoint(default, this)?.Y ?? 0;
        if (Math.Abs(top - ConsoleTop) < .5) return;
        ConsoleTop = top; Shell.Current?.UpdateWord();
    }

    private void Mark()
    {
        foreach (var chip in Recipes.Children.OfType<Chip>()) chip.IsChecked = (string?)chip.Tag == _weather.Name;
        Forecast.Text = Describe();
        PauseItem.Header = _weather.IsPaused ? "Let the sky move" : "Hold the sky still";
    }

    private string Describe() => _weather switch
    {
        { Thunder: > .45 } => "Stay off the piano lid and other high ground.",
        { Snow: > .2 } => "Cancel nothing. Pretend you had to.",
        { Rainbow: > .45 } => "Bring a bucket for the drips.",
        { Rain: > .65 } => "Ducks report ideal conditions.",
        { Rain: > .12 } => "A coat, but not that coat.",
        { Fog: > .5 } => "Wave at shapes. Most will wave back.",
        { Aurora: > .35 } => "Worth waking someone for.",
        { Wind: > .8 } => "Hats are now a shared resource.",
        _ => _weather.Mood switch
        {
            Mood.Night => "Clear enough to count things.", Mood.Dawn => "Nobody else is up. It is all yours.", Mood.Golden => "Everyone looks good. Take the photograph.",
            Mood.Dusk => "Porch weather.", _ => "Suspiciously pleasant.",
        },
    };

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        var narrow = e.NewSize.Width < 860; var phone = e.NewSize.Width < 600;
        Lower.ColumnDefinitions = new ColumnDefinitions(narrow ? "*" : "Auto,*"); Lower.RowDefinitions = new RowDefinitions(narrow ? "Auto,Auto" : "Auto"); Lower.RowSpacing = 16;
        Grid.SetColumn(ConfirmSide, narrow ? 0 : 1); Grid.SetRow(ConfirmSide, narrow ? 1 : 0);
        Dials.HorizontalAlignment = narrow ? Avalonia.Layout.HorizontalAlignment.Center : Avalonia.Layout.HorizontalAlignment.Left;
        Dials.Spacing = phone ? 12 : 22;
        foreach (var dial in Dials.Children.OfType<Dial>()) dial.Diameter = phone ? 62 : 80;
        Console.Margin = phone ? new Thickness(10, 0, 10, 82) : new Thickness(28, 0, 28, 28);
        Console.Padding = phone ? new Thickness(16, 14) : new Thickness(24, 20);
        Surprise.Content = phone ? null : "Surprise me";
    }
}
