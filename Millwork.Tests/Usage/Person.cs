using System.ComponentModel;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Millwork.Tests.Usage;

/// <summary>A view model with one property, for tests that bind a control the way an app does.</summary>
internal sealed class Model(object? value = null) : INotifyPropertyChanged
{
    private object? _value = value;

    public int Changes { get; private set; }

    public object? Value
    {
        get => _value;
        set
        {
            if (Equals(_value, value)) return;
            _value = value;
            Changes++;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>Somebody in front of a window: clicks, taps, drags and types, and never calls the control's own methods.</summary>
internal sealed class Person : IDisposable
{
    private static long _touch = 100;
    private readonly bool _finger;

    public Person(Control content, double width = 500, double height = 500, bool finger = false)
    {
        _finger = finger;
        Window = new Window { Width = width, Height = height, Background = Brushes.White, Content = content };
        Window.Show();
        Settle();
    }

    public Window Window { get; }

    public static void Settle()
    {
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Lets animations and timers run.</summary>
    public static void Wait(int milliseconds)
    {
        // Timers only run inside a dispatcher loop, not in RunJobs.
        for (var until = Environment.TickCount64 + milliseconds; Environment.TickCount64 < until;)
        {
            Settle();
            var frame = new DispatcherFrame();
            Task.Delay(10).ContinueWith(_ => Dispatcher.UIThread.Post(() => frame.Continue = false, DispatcherPriority.Background));
            Dispatcher.UIThread.PushFrame(frame);
        }

        Settle();
    }

    public T Find<T>(Func<T, bool>? match = null) where T : Visual => All<T>().First(x => match is null || match(x));

    /// <summary>Every visible element of a type, in the window and in its open popups.</summary>
    public IEnumerable<T> All<T>() where T : Visual =>
        Window.GetVisualDescendants().OfType<T>().Where(x => x.IsEffectivelyVisible && x.Bounds.Width > 0);

    public Point Center(Visual target, double x = .5, double y = .5) =>
        target.TranslatePoint(new Point(target.Bounds.Width * x, target.Bounds.Height * y), Window)
        ?? throw new InvalidOperationException($"{target} is not in the window.");

    public void Press(Visual target, double x = .5, double y = .5) => Press(Center(target, x, y));

    public void Press(Point at) => Drag(at, at);

    public void Press(string text) =>
        Press(All<TextBlock>().LastOrDefault(x => x.Text == text) ?? throw new InvalidOperationException(
            $"Nothing says '{text}'. There is: {string.Join(", ", All<TextBlock>().Select(x => x.Text))}"));

    public void Drag(Point from, Point to, int steps = 8, int hold = 0, KeyModifiers held = KeyModifiers.None)
    {
        var id = ++_touch;
        if (_finger) Touch("TouchBegin", from, id);
        else
        {
            Window.MouseMove(from, (RawInputModifiers)held);
            Window.MouseDown(from, MouseButton.Left, (RawInputModifiers)held);
        }

        Settle();
        for (var i = 1; from != to && i <= steps; i++)
        {
            var at = from + (to - from) * ((double)i / steps);
            if (_finger) Touch("TouchUpdate", at, id);
            else Window.MouseMove(at, RawInputModifiers.LeftMouseButton | (RawInputModifiers)held);
            Settle();
        }

        if (hold > 0) Wait(hold);
        if (_finger) Touch("TouchEnd", to, id);
        else Window.MouseUp(to, MouseButton.Left, (RawInputModifiers)held);
        Settle();
    }

    public void Type(string text)
    {
        foreach (var letter in text) Window.KeyTextInput(letter.ToString());
        Settle();
    }

    public void Key(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        Window.KeyPressQwerty(key, modifiers);
        Window.KeyReleaseQwerty(key, modifiers);
        Settle();
    }

    // The headless package has no touch, so this builds the event a phone would send.
    private void Touch(string kind, Point at, long id)
    {
        const BindingFlags any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        var input = typeof(InputElement).Assembly;
        var impl = typeof(TopLevel).GetProperty("PlatformImpl", any)!.GetValue(Window)!;
        var send = (Delegate)impl.GetType().GetProperty("Input", any)!.GetValue(impl)!;
        var type = input.GetType("Avalonia.Input.Raw.RawPointerEventType")!;
        var args = input.GetType("Avalonia.Input.Raw.RawTouchEventArgs")!;
        var constructor = args.GetConstructors(any).First(c => c.GetParameters().Any(p => p.ParameterType == typeof(Point)));
        var stamp = (ulong)Environment.TickCount64;
        send.DynamicInvoke(constructor.Invoke(constructor.GetParameters().Select(object? (p) =>
            p.ParameterType == typeof(Point) ? at
            : p.ParameterType == typeof(ulong) ? stamp
            : p.ParameterType == typeof(long) ? id
            : p.ParameterType == type ? Enum.Parse(type, kind)
            : p.ParameterType == typeof(RawInputModifiers) ? RawInputModifiers.None
            : p.ParameterType.IsInstanceOfType(Window) ? Window
            : Finger).ToArray()));
    }

    private static readonly object Finger = Activator.CreateInstance(typeof(InputElement).Assembly.GetType("Avalonia.Input.TouchDevice")!, true)!;

    public void Dispose()
    {
        Window.Close();
        Settle();
    }
}
