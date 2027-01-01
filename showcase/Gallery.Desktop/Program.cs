using Avalonia;
using Gallery;

internal static class Program
{
    // dotnet run --project showcase/Gallery.Desktop -- Backbeat
    [STAThread]
    public static void Main(string[] args) => GalleryApplication.Configure(args.FirstOrDefault()).UsePlatformDetect().LogToTrace().StartWithClassicDesktopLifetime(args);
}
