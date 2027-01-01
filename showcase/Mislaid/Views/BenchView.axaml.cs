using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Millwork.Controls;
using Mislaid.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class BenchView : UserControl
{
    public BenchView()
    {
        InitializeComponent();
        Night.SurplusFormatter = left => $"and {left}";
        Rough.CountFormatter = count => count >= 1000 ? $"{count / 1000d:0.#}k" : $"{count}";
        new Tooltip { Content = "There already", ShowArrow = true, RecentOpenDelay = 0, LeaveDelay = 0 }.AttachTo(Quick, 0);
        new Tooltip { Content = "Sorry, I was in the back", LeaveDelay = 600, ShowOnFocus = false }.AttachTo(Slow, 900, PlacementMode.Right);
        new Tooltip { Content = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8, Children = { new Picto { Kind = "hand-heart" }, new TextBlock { Text = "Tied by hand" } } }, AccessibleDescription = "Tied by hand", ShowArrow = true }.AttachTo(Rich, 0, PlacementMode.Bottom);
        // The square and the strip only know hue, saturation and brightness, so the page turns them into a color.
        Spectrum.PropertyChanged += (_, e) => { if (e.Property == ColorSpectrum.SaturationProperty || e.Property == ColorSpectrum.BrightnessProperty) Mix(); };
        Hue.PropertyChanged += (_, e) => { if (e.Property == ColorTrack.ValueProperty) Mix(); };
        DataContextChanged += (_, _) => { if (DataContext is BenchViewModel model) { model.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(model.Card)) Follow(model.Card); }; Follow(model.Card); } };
    }

    private bool _mixing;
    private void Mix()
    {
        if (_mixing || DataContext is not BenchViewModel model) return;
        _mixing = true; model.Card = new HsvColor(1, Math.Min(359.9, Hue.Value), Spectrum.Saturation, Spectrum.Brightness).ToRgb(); _mixing = false;
    }
    private void Follow(Color color)
    {
        if (_mixing) return;
        _mixing = true; var hsv = color.ToHsv(); Spectrum.Saturation = hsv.S; Spectrum.Brightness = hsv.V; if (hsv.S > 0) Hue.Value = hsv.H; _mixing = false;
    }

    private void OnRemoved(object? sender, RoutedEventArgs e) => DayBook.Write("Chip", $"Asked to go: {((Control)sender!).Name}");
    private void OnTilt(object? sender, RangeValueCommittedEventArgs e) => DayBook.Write("Dial", $"{e.PreviousValue:0} to {e.Value:0}, by {e.Source}");
    private void OnCut(object? sender, RangeValueCommittedEventArgs e) => DayBook.Write("Knob", $"{e.Value:0}, by {e.Source}");
    private void OnCopies(object? sender, RangeValueCommittedEventArgs e) => DayBook.Write("Slider", $"{e.Value:0} copies");
    private void OnInk(object? sender, EventArgs e) => DayBook.Write("Color picker", $"Ink {InkPicker.HexText}");
    private void OnRibbon(object? sender, PickerValueEventArgs<Color> e) => DayBook.Write("Color field", $"Ribbon {Ribbon.HexText}");
    private void OnRibbonLeft(object? sender, EventArgs e) => DayBook.Write("Color field", "Ribbon as it was");
    private void OnRibbonTried(object? sender, PickerValueEventArgs<Color> e) => DayBook.Write("Color field, trying", $"{e.Value}");
    private void OnRun(object? sender, EventArgs e) => DayBook.Write("Progress", "The run is done");
    private void OnWorn(object? sender, CompareEventArgs e) => DayBook.Write("Compare", $"{e.Position:P0}");
    private void OnTrail(object? sender, BreadcrumbEventArgs e) => DayBook.Write("Breadcrumb", $"Stop {e.Index + 1}: {e.Item}");
    private void OnFishing(object? sender, CancelEventArgs e) => DayBook.Write("Accordion", "Looking for the fishing line");
}
