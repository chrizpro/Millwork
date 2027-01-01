using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Logging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Walk;

/// <summary>Somebody at the counter: looks for things on the screen, presses them, types and drags.</summary>
public sealed class Visitor : IDisposable
{
    public Window Window { get; }
    public ShellViewModel Model { get; } = new();
    public static List<string> Complaints { get; } = [];

    public Visitor(string page, double width = 1360, double height = 900)
    {
        Logger.Sink = new Listener();
        Model.Open(page);
        Window = new Window { Width = width, Height = height, Content = new Shell { DataContext = Model } };
        Window.Show(); Settle();
    }

    public T Page<T>() where T : PageViewModel => Model.Pages.OfType<T>().Single();

    public void Settle() { for (var i = 0; i < 4; i++) { Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); } }

    public void Wait(int milliseconds)
    {
        var until = Environment.TickCount64 + milliseconds;
        do
        {
            var frame = new DispatcherFrame(); DispatcherTimer.RunOnce(() => frame.Continue = false, TimeSpan.FromMilliseconds(10)); Dispatcher.UIThread.PushFrame(frame); Settle();
        } while (Environment.TickCount64 < until);
    }

    /// <summary>Waits until something is true, for at most a few seconds.</summary>
    public bool Until(Func<bool> done, int most = 4000) { var end = Environment.TickCount64 + most; while (!done()) { if (Environment.TickCount64 > end) return false; Wait(20); } return true; }

    public T Get<T>(string? name = null) where T : Control => All<T>().LastOrDefault(control => name is null || control.Name == name) ?? throw new InvalidOperationException($"There is no {typeof(T).Name} {name} on the screen.");
    public IEnumerable<T> All<T>() where T : Control => TopLevels().SelectMany(root => root.GetVisualDescendants()).OfType<T>().Where(c => c.IsEffectivelyVisible);
    /// <summary>The topmost piece of text that reads like this.</summary>
    public Control Text(string text) => All<TextBlock>().LastOrDefault(block => Words(block) == text) ?? throw new InvalidOperationException($"Nothing on the screen says “{text}”.");
    public bool Says(string text) => All<TextBlock>().Any(block => Words(block).Contains(text, StringComparison.OrdinalIgnoreCase) && block.Bounds.Width > 0);
    private static string Words(TextBlock block) => block.Inlines is { Count: > 0 } lines ? lines.Text ?? "" : block.Text ?? "";

    private IEnumerable<Visual> TopLevels() => new Visual[] { Window }.Concat(Window.OwnedWindows).Concat(Popups);
    private IEnumerable<Visual> Popups => Window.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().Where(p => p.IsOpen).Select(p => p.Host as Visual).OfType<Visual>();

    public (TopLevel Root, Point At) Middle(Control control)
    {
        control.BringIntoView(); Settle();
        var root = TopLevel.GetTopLevel(control) ?? throw new InvalidOperationException($"{control} is not on the screen.");
        var at = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), root)!.Value;
        var hit = root.InputHitTest(at) as Visual;
        if (hit is null || control.IsEffectivelyEnabled && (control.Focusable || control is Millwork.Controls.SwipeActionRow) && hit != control && hit.IsVisualAncestorOf(control)) Complaints.Add($"A press on {control.GetType().Name} {control.Name} at {at} falls through it to {hit?.GetType().Name} {(hit as Control)?.Name}.");
        else if (!(hit == control || control.IsVisualAncestorOf(hit) || hit.IsVisualAncestorOf(control))) Complaints.Add($"{control.GetType().Name} {control.Name} at {at} is covered by {hit?.GetType().Name} {(hit as Control)?.Name}.");
        return (root, at);
    }

    public void Click(string text) => Click(Text(text));
    public void Click(Control control) { var (root, at) = Middle(control); ClickAt(root, at); }
    public void ClickAt(TopLevel root, Point at, RawInputModifiers held = 0) { root.MouseMove(at, held); root.MouseDown(at, MouseButton.Left, held); root.MouseUp(at, MouseButton.Left, held); Wait(60); }
    public void DoubleClick(Control control) { var (root, at) = Middle(control); root.MouseMove(at); for (var i = 0; i < 2; i++) { root.MouseDown(at, MouseButton.Left); root.MouseUp(at, MouseButton.Left); } Wait(60); }
    public void RightClick(Control control) { var (root, at) = Middle(control); root.MouseMove(at); root.MouseDown(at, MouseButton.Right); root.MouseUp(at, MouseButton.Right); Wait(60); }
    public void Hover(Control control) { var (root, at) = Middle(control); root.MouseMove(at); Wait(60); }
    public void Drag(Control control, double x, double y) { var (root, at) = Middle(control); DragFrom(root, at, new Vector(x, y)); }
    public void DragFrom(TopLevel root, Point from, Vector by, RawInputModifiers held = 0)
    {
        root.MouseMove(from, held); root.MouseDown(from, MouseButton.Left, held);
        for (var i = 1; i <= 12; i++) { root.MouseMove(from + by * i / 12, held | RawInputModifiers.LeftMouseButton); Wait(12); }
        root.MouseUp(from + by, MouseButton.Left, held); Wait(80);
    }
    public void Type(string words) { foreach (var letter in words) Window.KeyTextInput(letter.ToString()); Wait(40); }
    public void Key(string keys)
    {
        var gesture = KeyGesture.Parse(keys); var held = (RawInputModifiers)(int)gesture.KeyModifiers;
        Window.KeyPress(gesture.Key, held, PhysicalKey.None, null); Window.KeyRelease(gesture.Key, held, PhysicalKey.None, null); Wait(40);
    }

    public void Save(string path) { Settle(); using (var captured = Window.CaptureRenderedFrame()!) captured.Save(path); }
    public void Dispose() { Window.Content = null; Window.Close(); Dispatcher.UIThread.RunJobs(); }

    /// <summary>Collects what Avalonia warns about: bindings that fail, layout that loops, exceptions it swallowed.</summary>
    private sealed class Listener : ILogSink
    {
        public bool IsEnabled(LogEventLevel level, string area) => level >= LogEventLevel.Warning;
        public void Log(LogEventLevel level, string area, object? source, string messageTemplate) => Log(level, area, source, messageTemplate, []);
        public void Log(LogEventLevel level, string area, object? source, string messageTemplate, params object?[] values)
        {
            var text = messageTemplate; var at = 0;
            while (text.IndexOf('{') is >= 0 and var open && text.IndexOf('}', open) is > 0 and var close && at < values.Length) text = text[..open] + values[at++] + text[(close + 1)..];
            var line = $"[{level} {area}] {text} ({source?.GetType().Name} {(source as Control)?.Name})"; if (!Complaints.Contains(line)) Complaints.Add(line);
        }
    }
}
