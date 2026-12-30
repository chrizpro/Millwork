using System.Runtime.InteropServices;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification.Effects;

/// <summary>One picture of the window, compared with a small tolerance for smoothing.</summary>
public sealed class Picture(byte[] pixels, int width)
{
    private readonly byte[] _pixels = pixels;

    public bool LooksLike(Picture other) => Difference(other) == 0;

    /// <summary>
    /// Whether this picture is <paramref name="other"/> give or take how edges were smoothed, which can depend on
    /// what was drawn before. The leftover must be a sliver of what the property itself changes.
    /// </summary>
    public bool Matches(Picture other, Picture without) => Difference(other) <= other.Difference(without) / 20;

    private long Difference(Picture other)
    {
        if (_pixels.Length != other._pixels.Length) return long.MaxValue;
        var total = 0L;
        for (var i = 0; i < _pixels.Length; i++)
            if (Math.Abs(_pixels[i] - other._pixels[i]) is > 6 and var far) total += far;
        return total;
    }

    /// <summary>Whether anything clearly green was drawn, for effects that are only there for a moment.</summary>
    public bool HasGreen(Rect? within = null)
    {
        for (var i = 0; i < _pixels.Length; i += 4)
            if ((within is not { } area || area.Contains(new Point(i / 4 % width, i / 4 / width))) && _pixels[i + 1] > Math.Max(_pixels[i], _pixels[i + 2]) + 30) return true;
        return false;
    }

    /// <summary>Writes the picture as a file, to look at what a failing proof saw.</summary>
    public void Save(string path)
    {
        var size = new PixelSize(width, _pixels.Length / 4 / width);
        using var bitmap = new WriteableBitmap(size, new Vector(96, 96), Avalonia.Platform.PixelFormat.Rgba8888, Avalonia.Platform.AlphaFormat.Premul);
        using (var locked = bitmap.Lock()) Marshal.Copy(_pixels, 0, locked.Address, _pixels.Length);
        bitmap.Save(path);
    }

    public override string ToString() => "a picture";
}

/// <summary>A control in its own window, with the pointer and keyboard steps a person would take.</summary>
public sealed class Scene<T> where T : class
{
    private readonly StringBuilder _notes = new();

    internal Scene(T control, Window window)
    {
        Control = control;
        Window = window;
    }

    public T Control { get; }
    public Window Window { get; }

    /// <summary>What <see cref="Note"/> recorded, for proofs that watch events and callbacks.</summary>
    public string Notes => _notes.ToString();
    public void Note(object? value) => _notes.Append(value ?? "null").Append('|');

    public static byte[] Shoot(Window window)
    {
        using var frame = window.CaptureRenderedFrame()!;
        using var locked = ((WriteableBitmap)frame).Lock();
        var bytes = new byte[locked.RowBytes * locked.Size.Height];
        Marshal.Copy(locked.Address, bytes, 0, bytes.Length);
        return bytes;
    }

    /// <summary>Waits until three frames in a row are identical, or the time is up.</summary>
    public Scene<T> Settle(int atMost = 400)
    {
        byte[]? previous = null;
        var same = 0;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (same < 2 && clock.ElapsedMilliseconds < atMost)
        {
            Tick();
            var next = Shoot(Window);
            same = previous is not null && next.AsSpan().SequenceEqual(previous) ? same + 1 : 0;
            previous = next;
        }
        return this;
    }

    /// <summary>Lets real time pass, for delays, timers and animations.</summary>
    public Scene<T> Wait(int milliseconds)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < milliseconds) Tick();
        return this;
    }

    private static void Tick()
    {
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
        // A real loop for a moment: RunJobs alone never fires a DispatcherTimer.
        using var moment = new CancellationTokenSource(8);
        Dispatcher.UIThread.MainLoop(moment.Token);
    }

    /// <summary>The window as it is this instant, without waiting for it to settle.</summary>
    public Picture Snap() { Tick(); return new Picture(Shoot(Window), (int)Window.Width); }
    public Picture Picture() { Settle(); return new Picture(Shoot(Window), (int)Window.Width); }

    // ---- finding things ----------------------------------------------------------------------

    public IEnumerable<Visual> Visuals() => Window.GetVisualDescendants().Where(v => v.IsEffectivelyVisible);
    public IEnumerable<V> All<V>() where V : Visual => Visuals().OfType<V>();
    public V Find<V>(string? name = null) where V : Visual =>
        Visuals().OfType<V>().FirstOrDefault(v => name is null || (v as Control)?.Name == name)
        ?? throw new InvalidOperationException($"No visible {typeof(V).Name} {name}. Visible names: {string.Join(' ', Visuals().OfType<Control>().Select(c => c.Name).Where(n => n is not null).Distinct())}");
    public Control Part(string name) => Find<Control>(name);
    public bool Shows(string name) => Visuals().OfType<Control>().Any(v => v.Name == name && v.Bounds.Width > 0 && v.Opacity > 0);
    public Control Labelled(string text) =>
        Visuals().OfType<TextBlock>().FirstOrDefault(t => TextOf(t) == text)
        ?? throw new InvalidOperationException($"No text “{text}”. Visible: {Text()}");

    private static string TextOf(TextBlock block) => block.Inlines is { Count: > 0 } runs ? runs.Text ?? "" : block.Text ?? "";

    /// <summary>All text a person can read right now.</summary>
    public string Text() => string.Join(" / ", Visuals()
        .Select(v => v switch { TextBlock t => TextOf(t), Avalonia.Controls.Presenters.TextPresenter p => p.Text ?? "", _ => "" })
        .Where(t => t.Length > 0));

    public Rect BoundsOf(Visual visual) =>
        new(visual.TranslatePoint(default, Window) ?? throw new InvalidOperationException("Not in this window."), visual.Bounds.Size);

    /// <summary>The focused element's name, or its type when it has none.</summary>
    public string Focused() => Window.FocusManager?.GetFocusedElement() is Control c ? c.Name ?? c.GetType().Name : "nothing";

    // ---- acting ------------------------------------------------------------------------------

    public Scene<T> Hover(Visual visual, double x = 0.5, double y = 0.5) => HoverAt(At(visual, x, y));
    public Scene<T> HoverAt(Point point) { Window.MouseMove(point); return Settle(150); }
    public Scene<T> Leave() { Window.MouseMove(new Point(Window.Width - 1, Window.Height - 1)); return Settle(150); }

    public Scene<T> Click(Visual visual, double x = 0.5, double y = 0.5) => ClickAt(At(visual, x, y));
    public Scene<T> Click(string text) => Click(Labelled(text));
    public Scene<T> ClickPart(string name, double x = 0.5, double y = 0.5) => Click(Part(name), x, y);
    public Scene<T> ClickAt(Point point, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        Window.MouseMove(point, modifiers);
        Window.MouseDown(point, MouseButton.Left, modifiers);
        Window.MouseUp(point, MouseButton.Left, modifiers);
        return Settle();
    }

    public Scene<T> Down(Visual visual, double x = 0.5, double y = 0.5)
    {
        var point = At(visual, x, y);
        Window.MouseMove(point);
        Window.MouseDown(point, MouseButton.Left);
        return this;
    }
    public Scene<T> Up(Visual visual, double x = 0.5, double y = 0.5) { Window.MouseUp(At(visual, x, y), MouseButton.Left); return Settle(); }

    public Scene<T> Drag(Point from, Point to, int steps = 8, int stepTime = 0, bool release = true, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        Window.MouseMove(from, modifiers);
        Window.MouseDown(from, MouseButton.Left, modifiers);
        for (var i = 1; i <= steps; i++)
        {
            Window.MouseMove(from + (to - from) * i / steps, modifiers | RawInputModifiers.LeftMouseButton);
            if (stepTime > 0) Wait(stepTime); else Tick();
        }
        if (release) Window.MouseUp(to, MouseButton.Left, modifiers);
        return Settle();
    }

    private readonly TouchDevice _touch = (TouchDevice)Activator.CreateInstance(typeof(TouchDevice), true)!;
    private Point _finger;
    /// <summary>A finger going down, which waits where a mouse would hover.</summary>
    public void TouchDown(Visual visual) { _finger = At(visual); Touch(RawPointerEventType.TouchBegin); }
    public void TouchUp() => Touch(RawPointerEventType.TouchEnd);
    private void Touch(RawPointerEventType type)
    {
        // The headless window only offers a mouse, so the touch goes in the way the platform would send it.
        var impl = Window.PlatformImpl!;
        var input = (Action<RawInputEventArgs>)impl.GetType().GetProperty("Input")!.GetValue(impl)!;
        var root = (IInputRoot)Window;
        input((RawInputEventArgs)Activator.CreateInstance(typeof(RawTouchEventArgs), _touch, (ulong)Environment.TickCount64, root, type, _finger, RawInputModifiers.None, 1L)!);
        Tick();
    }

    /// <summary>The person switches to another app.</summary>
    public void Deactivate()
    {
        var impl = Window.PlatformImpl!;
        ((Action?)impl.GetType().GetProperty("Deactivated")!.GetValue(impl))?.Invoke();
        Tick();
    }

    public Scene<T> Wheel(Visual visual, double lines) { Window.MouseWheel(At(visual, 0.5, 0.5), new Vector(0, lines)); return Settle(); }

    public Scene<T> Press(params Key[] keys)
    {
        foreach (var key in keys) { Window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, null); Window.KeyRelease(key, RawInputModifiers.None, PhysicalKey.None, null); }
        return Settle(200);
    }
    public Scene<T> Press(Key key, RawInputModifiers modifiers)
    {
        Window.KeyPress(key, modifiers, PhysicalKey.None, null);
        Window.KeyRelease(key, modifiers, PhysicalKey.None, null);
        return Settle(200);
    }

    public Scene<T> Type(string text) { foreach (var c in text) Window.KeyTextInput(c.ToString()); return Settle(200); }
    public Scene<T> Focus(InputElement? element = null)
    {
        (element ?? (InputElement)(object)Control).Focus(NavigationMethod.Tab);
        return Settle(200);
    }

    public Point At(Visual visual, double x = 0.5, double y = 0.5)
    {
        var box = BoundsOf(visual);
        return new Point(box.X + box.Width * x, box.Y + box.Height * y);
    }
}
