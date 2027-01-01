using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;
using Mislaid.Controls;
using Mislaid.Data;

namespace Mislaid.ViewModels;

public partial class BenchViewModel() : PageViewModel("bench", "Tag bench", "Tags", "stamp")
{
    [ObservableProperty] private string _words = "K4511";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Size))] private int _sizeAt = 1;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Variant))] private int _variantAt = 2;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Shape))] private int _shapeAt = 2;
    [ObservableProperty] private bool _isRemovable = true;
    [ObservableProperty] private bool _isSelectable = true;
    [ObservableProperty] private bool _isAvailable = true;
    [ObservableProperty] private bool _hasPicto = true;
    public ControlSize Size => (ControlSize)Math.Max(0, SizeAt);
    public ChipVariant Variant => (ChipVariant)Math.Max(0, VariantAt);
    public ChipCut Shape => (ChipCut)Math.Max(0, ShapeAt);
    public string? Mark => HasPicto ? "tag" : null;
    partial void OnHasPictoChanged(bool value) => OnPropertyChanged(nameof(Mark));

    [ObservableProperty, NotifyPropertyChangedFor(nameof(CardBrush), nameof(InkBrush), nameof(Contrast))] private Color _card = Color.Parse("#F6D9A0");
    [ObservableProperty, NotifyPropertyChangedFor(nameof(InkBrush), nameof(Contrast))] private Color _ink = Color.Parse("#4A3410");
    [ObservableProperty] private double _cut = 26;
    [ObservableProperty] private double _hole = 9;
    [ObservableProperty] private double _line = 3;
    [ObservableProperty] private double _tilt;
    [ObservableProperty] private double _copies = 40;
    [ObservableProperty] private double _worn = 0.5;
    public IBrush CardBrush => new SolidColorBrush(Card);
    public IBrush InkBrush => new SolidColorBrush(Ink);

    /// <summary>Tags are read at arm's length in bad light, so the ink has to stand out from the card.</summary>
    public string Contrast { get { var ratio = Ratio(Card, Ink); return $"Contrast {ratio:0.0} to 1. {(ratio >= 4.5 ? "The night shift can read it." : "The night shift cannot read it.")}"; } }
    public static double Ratio(Color a, Color b)
    {
        static double Part(byte value) { var s = value / 255d; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); }
        static double Light(Color c) => 0.2126 * Part(c.R) + 0.7152 * Part(c.G) + 0.0722 * Part(c.B);
        var (x, y) = (Light(a), Light(b)); return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
    }

    [ObservableProperty] private bool _isPressing;
    [ObservableProperty] private double _printed;
    [ObservableProperty] private double _inked;
    public ObservableCollection<string> Spares { get; } = ["Fragile", "This way up", "Not a toy", "Alive", "Was alive"];

    [RelayCommand]
    private async Task Press()
    {
        IsPressing = true; Printed = Inked = 0;
        for (var i = 1; i <= 20; i++) { Inked = Math.Min(100, i * 7); Printed = i * 5; await Task.Delay(30); }
        IsPressing = false; DayBook.Write("Button", $"{Copies:0} tags pressed");
    }
    [RelayCommand] private void Peel(string spare) { Spares.Remove(spare); DayBook.Write("Chip", $"“{spare}” peeled off"); }
    [RelayCommand] private void Restock() { Spares.Clear(); foreach (var word in new[] { "Fragile", "This way up", "Not a toy", "Alive", "Was alive" }) Spares.Add(word); }
    [RelayCommand] private void Tapped(string way) => DayBook.Write("Chip", $"Pressed the one from way {way}");
}
