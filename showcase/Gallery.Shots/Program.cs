using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Logging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Gallery;

// Uses an app without a window and takes pictures of it.
//   Gallery.Shots <folder> <app> <width>x<height> [step...]
// Steps:  click:Words  click:#Name  click:Words@2 (the second one)  at:x,y  hover:Words  drag:#Name,dx,dy  type:words  key:Escape
//         wheel:x,y,lines  wait:ms  save:file (a PNG, or file.webp)  says:Words (complains when they are not there)  scale:2 (size of the pictures)
// Everything that Avalonia warns about is printed, and the exit code is the number of complaints.
Entry.App = args[1];
using var session = HeadlessUnitTestSession.StartNew(typeof(Entry));
Environment.Exit(await session.Dispatch(() => Tour.Run(args), default));

public static class Entry
{
    public static string App = "";
    public static AppBuilder BuildAvaloniaApp() => GalleryApplication.Configure(App).UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

public sealed class Tour : ILogSink
{
    private static readonly List<string> Complaints = [];
    private readonly Window _window;

    public static int Run(string[] args)
    {
        Logger.Sink = null;
        Directory.CreateDirectory(args[0]);
        var size = args[2].Split('x').Select(double.Parse).ToArray();
        try { new Tour(size[0], size[1], args.FirstOrDefault(a => a.StartsWith("scale:")) is { } scale ? double.Parse(scale[6..]) : 1).Walk(args[0], args[3..]); }
        catch (Exception problem) { Complaints.Add(problem.ToString()); }
        foreach (var complaint in Complaints) Console.WriteLine($"{args[1]}: {complaint}");
        return Complaints.Count;
    }

    private Tour(double width, double height, double scale)
    {
        Logger.Sink = this;
        Control view = GalleryApplication.Demo.CreateView();
        if (scale != 1) view = new LayoutTransformControl { LayoutTransform = new Avalonia.Media.ScaleTransform(scale, scale), Child = view };
        _window = new Window { Width = width * scale, Height = height * scale, Content = view };
        _window.Show(); Wait(350);
    }

    private void Walk(string folder, string[] steps)
    {
        foreach (var step in steps)
        {
            var kind = step.Split(':')[0]; var rest = step[(kind.Length + 1)..];
            try
            {
                switch (kind)
                {
                    case "click": Press(Middle(Find(rest))); break;
                    case "at": Press(ToPoint(rest)); break;
                    case "hover": _window.MouseMove(Middle(Find(rest))); Wait(250); break;
                    case "drag": { var p = rest.Split(','); Drag(Middle(Find(p[0])), new Vector(double.Parse(p[1]), double.Parse(p[2]))); break; }
                    case "pull": { var p = rest.Split(',').Select(double.Parse).ToArray(); Drag(new(p[0], p[1]), new Vector(p[2], p[3])); break; }
                    case "type": foreach (var letter in rest) _window.KeyTextInput(letter.ToString()); Wait(80); break;
                    case "key": { var g = KeyGesture.Parse(rest); _window.KeyPress(g.Key, (RawInputModifiers)(int)g.KeyModifiers, PhysicalKey.None, null); _window.KeyRelease(g.Key, (RawInputModifiers)(int)g.KeyModifiers, PhysicalKey.None, null); Wait(80); break; }
                    case "wheel": { var p = rest.Split(',').Select(double.Parse).ToArray(); _window.MouseMove(new(p[0], p[1])); _window.MouseWheel(new(p[0], p[1]), new Vector(0, p[2])); Wait(250); break; }
                    case "wait": Wait(int.Parse(rest)); break;
                    case "scale": break;
                    case "size": { var p = rest.Split('x').Select(double.Parse).ToArray(); _window.Width = p[0]; _window.Height = p[1]; Wait(200); break; }
                    case "says": if (!Blocks().Any(b => Words(b).Contains(rest, StringComparison.OrdinalIgnoreCase))) Complaints.Add($"Nothing on the screen says “{rest}”."); break;
                    case "save": Settle(); Save(Path.Combine(folder, rest)); break;
                    default: Complaints.Add($"Unknown step {step}"); break;
                }
            }
            catch (Exception problem) { Complaints.Add($"{step}: {problem.Message}\n{problem.StackTrace}"); }
        }
    }

    private void Save(string path)
    {
        using var frame = _window.CaptureRenderedFrame()!; if (!path.EndsWith(".webp")) { frame.Save(path + ".png"); return; }
        using var png = new MemoryStream(); frame.Save(png); png.Position = 0; using var bitmap = SkiaSharp.SKBitmap.Decode(png); using var file = File.Create(path); bitmap.Encode(file, SkiaSharp.SKEncodedImageFormat.Webp, 86);
    }

    private static Point ToPoint(string text) { var p = text.Split(',').Select(double.Parse).ToArray(); return new(p[0], p[1]); }
    private void Settle() { for (var i = 0; i < 4; i++) { Dispatcher.UIThread.RunJobs(); _window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); } }

    private void Wait(int milliseconds)
    {
        var until = Environment.TickCount64 + milliseconds;
        do { var frame = new DispatcherFrame(); DispatcherTimer.RunOnce(() => frame.Continue = false, TimeSpan.FromMilliseconds(10)); Dispatcher.UIThread.PushFrame(frame); Settle(); } while (Environment.TickCount64 < until);
    }

    private IEnumerable<Visual> Seen() => new Visual[] { _window }.Concat(_window.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().Where(p => p.IsOpen).Select(p => p.Host as Visual).OfType<Visual>())
        .SelectMany(root => root.GetVisualDescendants()).Where(v => v.IsEffectivelyVisible).Distinct();
    private IEnumerable<TextBlock> Blocks() => Seen().OfType<TextBlock>().Where(b => b.Bounds.Width > 0);
    private static string Words(TextBlock block) => block.Inlines is { Count: > 0 } lines ? lines.Text ?? "" : block.Text ?? "";

    private Control Find(string what)
    {
        var at = what.LastIndexOf('@'); var index = at > 0 && int.TryParse(what[(at + 1)..], out var number) ? number : 1; if (at > 0) what = what[..at];
        var all = what[0] == '#' ? Seen().OfType<Control>().Where(c => c.Name == what[1..]).ToList()
            : what[0] == '.' ? Seen().OfType<Control>().Where(c => c.Classes.Contains(what[1..])).ToList()
            : Blocks().Where(b => Words(b) == what).Cast<Control>().ToList();
        return all.ElementAtOrDefault(index - 1) ?? throw new InvalidOperationException($"there is no “{what}” on the screen");
    }

    private Point Middle(Control control)
    {
        control.BringIntoView(); Settle();
        var root = TopLevel.GetTopLevel(control)!; var at = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), root)!.Value;
        var hit = root.InputHitTest(at) as Visual;
        if (hit is null || !(hit == control || control.IsVisualAncestorOf(hit) || hit.IsVisualAncestorOf(control))) Complaints.Add($"{control.GetType().Name} {control.Name} {(control as TextBlock)?.Text} at {at} is covered by {hit?.GetType().Name} {(hit as Control)?.Name}.");
        return at;
    }

    private void Press(Point at) { _window.MouseMove(at); _window.MouseDown(at, MouseButton.Left); _window.MouseUp(at, MouseButton.Left); Wait(350); }
    private void Drag(Point from, Vector by)
    {
        _window.MouseMove(from); _window.MouseDown(from, MouseButton.Left);
        for (var i = 1; i <= 12; i++) { _window.MouseMove(from + by * i / 12, RawInputModifiers.LeftMouseButton); Wait(14); }
        _window.MouseUp(from + by, MouseButton.Left); Wait(300);
    }

    public bool IsEnabled(LogEventLevel level, string area) => level >= LogEventLevel.Warning;
    public void Log(LogEventLevel level, string area, object? source, string messageTemplate) => Log(level, area, source, messageTemplate, []);
    public void Log(LogEventLevel level, string area, object? source, string messageTemplate, params object?[] values)
    {
        var text = messageTemplate; var at = 0;
        while (text.IndexOf('{') is >= 0 and var open && text.IndexOf('}', open) is > 0 and var close && at < values.Length) text = text[..open] + values[at++] + text[(close + 1)..];
        var line = $"[{level} {area}] {text} ({source?.GetType().Name} {(source as Control)?.Name})"; if (!Complaints.Contains(line)) Complaints.Add(line);
    }
}
