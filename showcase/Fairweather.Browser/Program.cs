using Avalonia;
using Avalonia.Browser;
using Fairweather;

internal static class Program
{
    private static Task Main(string[] args)
    {
        // main.js passes the page address, so ?page=orders opens that page directly.
        if (args.Length > 0 && Uri.TryCreate(args[0], UriKind.Absolute, out var address))
            App.StartPage = address.Query.TrimStart('?').Split('&').FirstOrDefault(pair => pair.StartsWith("page="))?[5..];
        return AppBuilder.Configure<App>().WithFairweatherFonts().StartBrowserAppAsync("out");
    }
}
