using System.Runtime.InteropServices.JavaScript;
using Avalonia;
using Avalonia.Browser;
using Gallery;

internal static partial class Program
{
    private static async Task Main(string[] args)
    {
        foreach (var pair in new Uri(args[1]).Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
            Platform.Query[pair.Split('=')[0]] = Uri.UnescapeDataString(pair.Split('=').ElementAtOrDefault(1) ?? "");
        await JSHost.ImportAsync("drums", "../drums.js");
        Platform.PlayDrum = Play;
        await GalleryApplication.Configure(args[0]).StartBrowserAppAsync("out");
    }

    [JSImport("play", "drums")]
    private static partial void Play(string drum, double volume, double tune, double decay, double wait);
}
