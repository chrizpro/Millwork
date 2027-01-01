using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using Millwork.Controls;
using SkiaSharp;

namespace Fixer;

public partial class Shell : UserControl
{
    public static readonly IValueConverter IsZero = new FuncValueConverter<int, bool>(value => value == 0);
    private readonly Room _room = new();

    public Shell()
    {
        InitializeComponent(); Print.StripChosen += _room.Choose; _room.Said += text => Toasts.Show(text, AlertSeverity.Neutral);
        _room.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Room.IsDark)) LampButton.Icon = _room.IsDark ? "lightbulb-off" : "lightbulb"; };
        DataContext = _room;
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e); foreach (var slider in this.GetVisualDescendants().OfType<Millwork.Controls.Slider>().Where(s => s.Classes.Contains("both"))) slider.ValueTextFormatter = Room.Signed;
    }

    private async void OnOpen(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanOpen: true } storage) { _room.Say("This device cannot open files here"); return; }
        var files = await storage.OpenFilePickerAsync(new() { Title = "Open a photo", FileTypeFilter = [FilePickerFileTypes.ImageAll] }); if (files.Count == 0) return;
        await using var stream = await files[0].OpenReadAsync(); var copy = new MemoryStream(); await stream.CopyToAsync(copy); copy.Position = 0;
        if (Lab.Read(copy) is { } photo) _room.Bring(Path.GetFileNameWithoutExtension(files[0].Name), photo); else _room.Say("That file is not a photo Fixer can read");
    }

    private async void OnSave(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this)?.StorageProvider is not { CanSave: true } storage) { _room.Say("This device cannot save files here"); return; }
        var isPng = _room.FileKind == 1; var kind = isPng ? "png" : "jpg";
        var file = await storage.SaveFilePickerAsync(new() { Title = "Export", SuggestedFileName = $"{_room.Title}.{kind}", DefaultExtension = kind, FileTypeChoices = [isPng ? FilePickerFileTypes.ImagePng : FilePickerFileTypes.ImageJpg] }); if (file is null) return;
        _room.IsBusy = true; await Task.Delay(30);
        try
        {
            using var print = Lab.Print(_room.Frame.Negative, _room.Recipe, Math.Max(_room.Frame.Negative.Width, _room.Frame.Negative.Height)); using var data = print.Encode(isPng ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg, (int)_room.Quality);
            await using (var stream = await file.OpenWriteAsync()) await stream.WriteAsync(data.ToArray()); _room.IsExporting = false; _room.Say($"Saved {file.Name}");
        }
        finally { _room.IsBusy = false; }
    }
}
