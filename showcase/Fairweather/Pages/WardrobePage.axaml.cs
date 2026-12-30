using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Millwork;
using Millwork.Controls;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Sky;
using Fairweather.Themes;
using Button = Millwork.Controls.Button;

namespace Fairweather.Pages;

public partial class WardrobePage : SkyPage
{
    private readonly Wardrobe _wardrobe = Wardrobe.Current;
    private bool _syncing;

    public WardrobePage()
    {
        DataContext = _wardrobe;
        InitializeComponent();

        Dye.Palette = [.. new uint[] { 0xFFE0447A, 0xFFE8590C, 0xFFB8860B, 0xFF2B8A3E, 0xFF0C8599, 0xFF1C6DD0, 0xFF6741D9, 0xFF343A40 }.Select(Color.FromUInt32)];
        Dye.ColorChanged += (_, _) => { if (!_syncing) _wardrobe.Accent = Dye.Color; };
        Undress.Click += (_, _) => { _wardrobe.Accent = null; _wardrobe.Roundness = 1.35; _wardrobe.FollowsSky = true; };
        _wardrobe.Changed += (_, _) => Judge();

        foreach (var (name, key, ink) in new[]
                 {
                     ("Surface", "MillworkBrushSurface", "MillworkBrushForeground"), ("Raised", "MillworkBrushSurfaceRaised", "MillworkBrushForeground"), ("Variant", "MillworkBrushSurfaceVariant", "MillworkBrushForeground"), ("Ink", "MillworkBrushForeground", "MillworkBrushSurface"),
                     ("Primary", "MillworkBrushPrimary", "MillworkBrushForegroundOnAccent"), ("Hover", "MillworkBrushPrimaryHover", "MillworkBrushForegroundOnAccent"), ("Subtle", "MillworkBrushPrimarySubtle", "MillworkBrushPrimaryText"), ("Outline", "MillworkBrushOutline", "MillworkBrushForeground"),
                 })
            Swatches.Children.Add(new Border { Classes = { "swatch" }, Background = _wardrobe.Brush(key), Child = new TextBlock { Text = name, Foreground = _wardrobe.Brush(ink), FontWeight = FontWeight.SemiBold, FontSize = 13 } });

        foreach (var variant in Enum.GetValues<ButtonVariant>()) Buttons.Children.Add(new Button { Classes = { "sample" }, Variant = variant, Content = variant switch { ButtonVariant.DangerOutlined => "Danger, outlined", _ => variant.ToString() } });
        Buttons.Children.Add(new Button { Classes = { "sample" }, Shape = ButtonShape.Pill, Content = "Pill", Icon = new Glyph { Kind = "feather", Size = 16 } });
        Buttons.Children.Add(new Button { Classes = { "sample" }, Shape = ButtonShape.Square, Content = "Square", Variant = ButtonVariant.Tonal });
        Buttons.Children.Add(new Button { Classes = { "sample" }, IsLoading = true, LoadingText = "Drying", Variant = ButtonVariant.Tonal });
        Buttons.Children.Add(new Button { Classes = { "sample" }, IsEnabled = false, Content = "Hung up" });
        Pick.ItemsSource = new[] { "Linen", "Oilskin", "Fog, brushed" };

        Drops.SymbolGeometry = Geometry.Parse("M 12,1 C 15,7 20,11 20,15.5 A 8,7.5 0 0 1 4,15.5 C 4,11 9,7 12,1 Z");
        PlainPress.Click += (_, _) => Pour(); CloudPress.Click += (_, _) => Pour();

        Drama.Mapping = new DramaticScale(); Drama.ValueTextFormatter = value => value switch { <= 1 => "None at all", >= 9 => "Opera", > 4 and < 6 => "Medium, really?", _ => value.ToString("0.0") };
        BuildStubborn();
        Shy.Click += (_, _) => { Shy.Content = "Oh, hello"; Shy.Compose(); };
        BuildLanguage();
        Judge();
    }

    private static void Pour() { var weather = Weather.Current; weather.Rain = weather.Rain > .3 ? 0 : .8; }

    private void Judge()
    {
        var outfit = _wardrobe.Outfit; _syncing = true; Dye.Color = outfit.Primary; _syncing = false;
        var contrast = Outfit.Contrast(outfit.Primary, outfit.OnPrimary);
        Verdict.Text = $"Words on this color stand out {contrast:0.0} to 1. {(contrast >= 7 ? "Legible from the next county." : contrast >= 4.5 ? "Good at any size." : "Fine for large words, so we switched the ink to the better of two.")}";
    }

    private void BuildStubborn()
    {
        var words = new TextBlock { Text = "You could close this. People do. I just think we were getting somewhere.", TextWrapping = TextWrapping.Wrap };
        var yes = new Button { Content = "All right, I'll stay a moment" };
        var dialog = new StubbornDialog { Title = "Before you go", Content = words, Footer = yes };
        dialog.Opened += (_, _) => words.Text = "You could close this. People do. I just think we were getting somewhere.";
        dialog.Refused += (_, tries) => words.Text = tries == 1 ? "I felt that. Was it something I said? I can change my padding." : "One more and I really will go. You will miss my rounded corners.";
        yes.Click += (_, _) => { dialog.Close(); Shell.Current?.Say("It has never been happier."); };
        OpenStubborn.Click += (_, _) => dialog.Open();
        Shell.Current?.Adopt(dialog);
    }

    private void BuildLanguage()
    {
        Crew.ItemsSource = Records.Clients; Crew.ItemLabelSelector = client => ((Client)client).Name;
        Sail.SelectedDate = Records.Today; Flag.Color = Color.FromRgb(0x1C, 0x6D, 0xD0);
        Tongue.SelectionChanged += (_, _) =>
        {
            if (Shell.Current is not { } shell) return;
            MillworkPreferences.SetStrings(shell, Tongue.SelectedIndex switch
            {
                1 => new MillworkStrings(Apply: "Aye", Cancel: "Belay that", Retry: "Have at it again", Loading: "Hauling anchor", NoResults: "No such soul aboard", Remove: "Overboard"),
                2 => new MillworkStrings(Apply: "If you would be so kind", Cancel: "On reflection, no", Retry: "Might we try once more", Loading: "One moment, with apologies", NoResults: "Nobody is in at present, so sorry", Remove: "Excuse from the table"),
                _ => new MillworkStrings(),
            });
        };
        Still.IsCheckedChanged += (_, _) => { if (Shell.Current is { } shell) MillworkPreferences.SetReduceMotion(shell, Still.IsChecked == true); Weather.Current.IsPaused = Still.IsChecked == true; };
    }
}
