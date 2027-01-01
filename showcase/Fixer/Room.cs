using Avalonia;
using Avalonia.Styling;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkiaSharp;

namespace Fixer;

public sealed partial class Frame(string name, SKImage negative, double stars, Recipe recipe) : ObservableObject
{
    public string Name { get; } = name;
    public SKImage Negative { get; } = negative;
    public string Number { get; set; } = "";
    public string Size => $"{Negative.Width} by {Negative.Height}";
    [ObservableProperty] private double _stars = stars;
    [ObservableProperty] private Recipe _recipe = recipe;
    public Stack<(string What, Recipe Recipe)> Past { get; } = new();
    public Stack<(string What, Recipe Recipe)> Future { get; } = new();
}

/// <summary>A finish that is one press away. It keeps how the photo was cut.</summary>
public sealed partial class Finish(string name, Recipe recipe) : ObservableObject
{
    public string Name { get; } = name;
    public Recipe Recipe { get; } = recipe;
    [ObservableProperty] private SKImage? _negative;
    [ObservableProperty] private bool _isChosen;
}

public sealed partial class Room : ObservableObject
{
    public System.Collections.ObjectModel.ObservableCollection<Frame> Frames { get; } = [];
    public IReadOnlyList<Finish> Finishes { get; } =
    [
        new("As shot", new()), new("Late sun", new() { Warmth = 34, Exposure = 6, Contrast = 18, Highlights = -22, Saturation = 12, Vignette = 22 }),
        new("Hard paper", new() { IsMono = true, Glass = 3, Contrast = 62, Grain = 24, Vignette = 26 }), new("Soft paper", new() { IsMono = true, Glass = 1, Contrast = -16, Shadows = 24, Grain = 16, Fade = 14 }),
        new("Sepia bath", new() { IsMono = true, Bath = 1, Contrast = 14, Fade = 12, Grain = 22, Vignette = 38 }), new("Blueprint", new() { IsMono = true, Bath = 3, Glass = 2, Contrast = 34 }),
        new("Found slide", new() { Warmth = 16, Tint = 26, Saturation = -18, Fade = 56, Contrast = 10, Grain = 26 }), new("Before dawn", new() { Exposure = -30, Warmth = -46, Saturation = -24, Shadows = 24, Contrast = 22, Vignette = 40 }),
    ];
    public IReadOnlyList<string> Glasses { get; } = ["No filter", "Yellow", "Orange", "Red", "Green", "Blue"];
    public IReadOnlyList<string> Baths { get; } = ["No toner", "Sepia", "Selenium", "Blue"];

    [ObservableProperty] private Frame _frame;
    [ObservableProperty] private int _mode;
    [ObservableProperty] private int _stripOf;
    [ObservableProperty] private double _zoom = 1;
    [ObservableProperty] private bool _isDark;
    [ObservableProperty] private double[][]? _counts;
    [ObservableProperty] private bool _isExporting;
    [ObservableProperty] private double _quality = 90;
    [ObservableProperty] private int _fileKind;
    [ObservableProperty] private bool _isBusy;
    private DateTime _touched; private string _lastWhat = ""; private readonly DispatcherTimer _later = new() { Interval = TimeSpan.FromMilliseconds(60) };

    public Room()
    {
        void Add(string name, string file, double stars, Recipe? recipe = null) => Frames.Add(new Frame(name, Lab.Open(file), stars, recipe ?? new()) { Number = $"{Frames.Count + 11}" });
        Add("Monument Valley, fog lifting", "monument-sun", 5); Add("Golden Gate, San Francisco", "golden-gate", 4); Add("Imperial Sand Dunes", "dunes", 4, Finishes[2].Recipe); Add("Concert hall, Los Angeles", "concert-hall", 5);
        Add("Yosemite Valley", "yosemite", 3, new() { IsMono = true, Glass = 2, Contrast = 38 }); Add("Canyon rim", "canyon-rim", 4); Add("Fourth of July, Washington", "fireworks", 3); Add("Lake in October", "autumn-lake", 4); Add("Wildflowers, Mount Rainier", "wildflowers", 2); Add("Road through the desert", "desert-road", 4, Finishes[4].Recipe);
        _frame = Frames[0]; _later.Tick += (_, _) => { _later.Stop(); Counts = Lab.Count(Frame.Negative, Recipe); }; Show();
    }

    public Recipe Recipe => Frame.Recipe;
    public string Title => Frame.Name;
    /// <summary>What the picker in the film strip is bound to. It lets go of nothing, so there is always a photo.</summary>
    public Frame? Picked { get => Frame; set { if (value is not null) Frame = value; } }
    partial void OnFrameChanged(Frame value) { _lastWhat = ""; Show(); OnPropertyChanged(nameof(Picked)); OnPropertyChanged(nameof(Title)); }

    private void Show()
    {
        foreach (var finish in Finishes) { finish.Negative = Frame.Negative; finish.IsChosen = finish.Recipe with { Cut = Recipe.Cut, Turn = Recipe.Turn } == Recipe; }
        foreach (var name in new[] { nameof(Recipe), nameof(Exposure), nameof(Contrast), nameof(Highlights), nameof(Shadows), nameof(Warmth), nameof(Tint), nameof(Saturation), nameof(IsMono), nameof(Glass), nameof(Bath), nameof(Fade), nameof(Grain), nameof(Vignette), nameof(Turn), nameof(Cut), nameof(Strips), nameof(StripLabels), nameof(IsChanged), nameof(LastStep) }) OnPropertyChanged(name);
        UndoCommand.NotifyCanExecuteChanged(); RedoCommand.NotifyCanExecuteChanged(); ResetCommand.NotifyCanExecuteChanged(); _later.Stop(); _later.Start();
    }

    /// <summary>Every change goes through here. Changes to one thing in a row are one step for undo.</summary>
    private void Change(string what, Recipe recipe)
    {
        if (recipe == Recipe) return; if (what != _lastWhat || DateTime.UtcNow - _touched > TimeSpan.FromSeconds(1.2)) Frame.Past.Push((what, Recipe)); _lastWhat = what; _touched = DateTime.UtcNow; Frame.Future.Clear(); Frame.Recipe = recipe; Show();
    }

    public double Exposure { get => Recipe.Exposure; set => Change("Exposure", Recipe with { Exposure = Math.Round(value) }); }
    public double Contrast { get => Recipe.Contrast; set => Change("Contrast", Recipe with { Contrast = Math.Round(value) }); }
    public double Highlights { get => Recipe.Highlights; set => Change("Highlights", Recipe with { Highlights = Math.Round(value) }); }
    public double Shadows { get => Recipe.Shadows; set => Change("Shadows", Recipe with { Shadows = Math.Round(value) }); }
    public double Warmth { get => Recipe.Warmth; set => Change("Warmth", Recipe with { Warmth = Math.Round(value) }); }
    public double Tint { get => Recipe.Tint; set => Change("Tint", Recipe with { Tint = Math.Round(value) }); }
    public double Saturation { get => Recipe.Saturation; set => Change("Saturation", Recipe with { Saturation = Math.Round(value) }); }
    public bool IsMono { get => Recipe.IsMono; set => Change(value ? "Black and white" : "Color", Recipe with { IsMono = value }); }
    public int Glass { get => Recipe.Glass; set { if (value >= 0) Change("Filter", Recipe with { Glass = value }); } }
    public int Bath { get => Recipe.Bath; set { if (value >= 0) Change("Toner", Recipe with { Bath = value }); } }
    public double Fade { get => Recipe.Fade; set => Change("Fade", Recipe with { Fade = Math.Round(value) }); }
    public double Grain { get => Recipe.Grain; set => Change("Grain", Recipe with { Grain = Math.Round(value) }); }
    public double Vignette { get => Recipe.Vignette; set => Change("Dark corners", Recipe with { Vignette = Math.Round(value) }); }
    public double Turn { get => Recipe.Turn; set => Change("Straighten", Recipe with { Turn = Math.Round(value, 1) }); }
    public int Cut { get => Recipe.Cut; set { if (value >= 0) Change("Crop", Recipe with { Cut = value }); } }

    // The test strip: seven bands of the same photo, each a step further.
    private static readonly double[] Steps = [-60, -40, -20, 0, 20, 40, 60];
    private double Base => StripOf switch { 1 => Recipe.Contrast, 2 => Recipe.Warmth, _ => Recipe.Exposure };
    private double Level(int band) => Math.Clamp(Base + Steps[band], -100, 100);
    private Recipe With(double level) => StripOf switch { 1 => Recipe with { Contrast = level }, 2 => Recipe with { Warmth = level }, _ => Recipe with { Exposure = level } };
    public IReadOnlyList<Recipe> Strips => [.. Steps.Select((_, i) => With(Level(i)))];
    public IReadOnlyList<string> StripLabels => [.. Steps.Select((_, i) => Signed(Level(i)))];
    public static string Signed(double value) => value > 0 ? $"+{value:0}" : value < 0 ? $"\u2212{-value:0}" : "0";
    public void Choose(int band) { Change("Test strip", With(Level(band))); Mode = 0; }
    public bool IsStrip => Mode == 2;
    public EaselMode Easel => (EaselMode)Math.Max(0, Mode);
    /// <summary>The lamp goes red for a test strip, as in a real darkroom.</summary>
    partial void OnModeChanged(int value) { OnPropertyChanged(nameof(Easel)); OnPropertyChanged(nameof(IsStrip)); IsDark = value == 2; }
    partial void OnStripOfChanged(int value) { OnPropertyChanged(nameof(Strips)); OnPropertyChanged(nameof(StripLabels)); }
    partial void OnIsDarkChanged(bool value) { if (Application.Current is { } app) app.RequestedThemeVariant = value ? ThemeVariant.Dark : ThemeVariant.Light; }

    public bool IsChanged => Recipe != Recipe.Plain;
    public string LastStep => Frame.Past.TryPeek(out var step) ? $"Undo {step.What.ToLowerInvariant()}" : "Nothing to undo";
    [RelayCommand(CanExecute = nameof(CanUndo))] private void Undo() { var (what, recipe) = Frame.Past.Pop(); Frame.Future.Push((what, Recipe)); Frame.Recipe = recipe; _lastWhat = ""; Show(); }
    private bool CanUndo => Frame.Past.Count > 0;
    [RelayCommand(CanExecute = nameof(CanRedo))] private void Redo() { var (what, recipe) = Frame.Future.Pop(); Frame.Past.Push((what, Recipe)); Frame.Recipe = recipe; _lastWhat = ""; Show(); }
    private bool CanRedo => Frame.Future.Count > 0;
    [RelayCommand(CanExecute = nameof(IsChanged))] private void Reset() => Change("Start again", new Recipe());
    [RelayCommand] private void Apply(Finish finish) => Change(finish.Name, finish.Recipe with { Cut = Recipe.Cut, Turn = Recipe.Turn });
    [RelayCommand] private void ToAll() { foreach (var frame in Frames) if (frame != Frame) { frame.Past.Push(("Same as the others", frame.Recipe)); frame.Recipe = Recipe with { Cut = frame.Recipe.Cut, Turn = frame.Recipe.Turn }; } Said?.Invoke($"All {Frames.Count} photos now look like this one"); }
    [RelayCommand] private void View(string mode) => Mode = int.Parse(mode);
    [RelayCommand] private void Lamp() => IsDark = !IsDark;
    [RelayCommand] private void Fit() => Zoom = 1;
    [RelayCommand] private void Export() => IsExporting = true;
    public event Action<string>? Said;
    public void Say(string text) => Said?.Invoke(text);
    public void Bring(string name, SKImage negative) { var frame = new Frame(name, negative, 0, new()) { Number = $"{Frames.Count + 11}" }; Frames.Add(frame); Frame = frame; }
}
