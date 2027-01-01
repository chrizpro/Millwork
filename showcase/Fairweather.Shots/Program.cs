using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Fairweather;
using Fairweather.Sky;
using Fairweather.Themes;

// Renders pages to PNG files without a window or a GPU:
//   Fairweather.Shots <folder> <page[,page...]|all> <width>x<height> [recipe] [scroll|full] [steps] [name]
// Steps run before the picture is taken, with a real pointer and keyboard, and are separated by semicolons:
//   click:Name  click:"Text"  type:words  key:Enter  wait:400  scroll:300  drag:Name,dx,dy  hover:Name
var output = args[0]; Directory.CreateDirectory(output);
var pages = args[1] == "all" ? Shell.Destinations.Select(d => d.Key).ToArray() : args[1].Split(',');
var size = args[2].Split('x').Select(double.Parse).ToArray();
var recipe = args.Length > 3 ? args[3] : ""; var scroll = args.Length > 4 ? args[4] : "0";
var steps = args.Length > 5 ? args[5].Split(';', StringSplitOptions.RemoveEmptyEntries) : []; var suffix = args.Length > 6 ? "-" + args[6] : "";
SkyStill.PaintImmediately = true;
using var session = HeadlessUnitTestSession.StartNew(typeof(Entry));
var failed = await session.Dispatch(() =>
{
    var failures = 0;
    if (WeatherRecipe.House.FirstOrDefault(r => r.Name == recipe) is { } chosen) Weather.Current.Apply(chosen);
    Weather.Current.Detail = SkyDetail.Balanced;
    foreach (var page in pages)
    {
        try
        {
            var shell = new Shell(); var window = new Window { Width = size[0], Height = size[1], Content = shell };
            shell.GoTo(page); window.Show(); Wardrobe.Current.Settle(); Settle(window);
            if (shell.GetVisualDescendants().OfType<Fairweather.Controls.SkyPage>().FirstOrDefault()?.Offset is > 0 and var opened) { failures++; Console.WriteLine($"{page} opens scrolled down by {opened:0}."); }
            if (scroll == "full" && shell.GetVisualDescendants().OfType<Fairweather.Controls.SkyPage>().FirstOrDefault()?.Scroller is { } full) { window.Height = Math.Min(6000, full.Extent.Height + 4); Settle(window); }
            else if (shell.GetVisualDescendants().OfType<Fairweather.Controls.SkyPage>().FirstOrDefault()?.Scroller is { } s) { s.Offset = new Vector(0, double.Parse(scroll == "full" ? "0" : scroll)); Settle(window); }
            foreach (var step in steps) { var from = Environment.TickCount64; Take(step, window, shell); if (Environment.TickCount64 - from is > 2000 and var took) Console.WriteLine($"{step} took {took} ms."); }
            SkyPainter.IsExact = true; shell.SkyView.Snap(); shell.SkyView.Step(21);
            Settle(window);
            using (var captured = window.CaptureRenderedFrame()!) captured.Save(Path.Combine(output, $"{page}-{size[0]}{(recipe.Length > 0 ? "-" + recipe.Replace(' ', '-').ToLowerInvariant() : "")}{(scroll is "0" or "full" ? "" : "-" + scroll)}{suffix}.png"));
            SkyPainter.IsExact = false; window.Content = null; window.Close();
        }
        catch (Exception problem) { failures++; Console.WriteLine($"{page}: {problem}"); }
    }
    return failures;
}, default);
Environment.Exit(failed);

static void Take(string step, Window window, Shell shell)
{
    var (verb, rest) = (step.Split(':')[0], step[(step.IndexOf(':') + 1)..]);
    switch (verb)
    {
        case "click": { var at = Center(rest, window); window.MouseMove(at); window.MouseDown(at, MouseButton.Left); window.MouseUp(at, MouseButton.Left); break; }
        case "hover": window.MouseMove(Center(rest, window)); break;
        case "drag":
        {
            var parts = rest.Split(','); var from = Center(parts[0], window); var by = new Vector(double.Parse(parts[1]), double.Parse(parts[2]));
            window.MouseMove(from); window.MouseDown(from, MouseButton.Left);
            for (var i = 1; i <= 10; i++) { window.MouseMove(from + by * i / 10, RawInputModifiers.LeftMouseButton); Wait(window, 16); }
            window.MouseUp(from + by, MouseButton.Left); break;
        }
        case "type": window.KeyTextInput(rest); break;
        case "key": { var gesture = KeyGesture.Parse(rest); var held = (RawInputModifiers)(int)gesture.KeyModifiers; window.KeyPress(gesture.Key, held, PhysicalKey.None, null); window.KeyRelease(gesture.Key, held, PhysicalKey.None, null); break; }
        case "wait": Wait(window, int.Parse(rest)); break;
        case "scroll": shell.GetVisualDescendants().OfType<Fairweather.Controls.SkyPage>().First().Scroller!.Offset = new Vector(0, double.Parse(rest)); break;
        default: throw new ArgumentException($"Unknown step '{step}'.");
    }
    Wait(window, 120);
}

// A name finds the control called that; a name in quotes finds the one that shows that text. The topmost one wins.
static Point Center(string name, Window window)
{
    var quoted = name.StartsWith('"'); var wanted = name.Trim('"');
    var found = window.GetVisualDescendants().OfType<Control>().LastOrDefault(c => c.IsEffectivelyVisible && c.Bounds.Width > 0 && (quoted ? c is TextBlock text && text.Text == wanted : c.Name == wanted))
                ?? throw new InvalidOperationException($"Nothing visible is called {name}.");
    found.BringIntoView(); Settle(window);
    var at = found.TranslatePoint(new Point(found.Bounds.Width / 2, found.Bounds.Height / 2), window)!.Value;
    var hit = window.InputHitTest(at) as Visual;
    if (hit is null || !(hit == found || found.IsVisualAncestorOf(hit) || hit.IsVisualAncestorOf(found))) Console.WriteLine($"{name} at {at} is covered by {hit?.GetType().Name} {(hit as Control)?.Name}.");
    return at;
}

static void Wait(Window window, int milliseconds)
{
    var until = Environment.TickCount64 + milliseconds;
    do { Settle(window); Thread.Sleep(8); } while (Environment.TickCount64 < until);
}

static void Settle(Window window) { for (var i = 0; i < 4; i++) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); } }

public static class Entry
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseSkia().WithFairweatherFonts().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
