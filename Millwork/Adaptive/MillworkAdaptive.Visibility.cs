using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace Millwork.Adaptive;

public static partial class MillworkAdaptive
{
    /// <summary>
    /// Hides a control in windows that are smaller than this. <c>Medium</c> keeps it off phones, and <c>Expanded</c>
    /// shows it in wide windows only. A control that the application hides itself stays hidden.
    /// </summary>
    public static readonly AttachedProperty<FormFactor> VisibleFromProperty =
        AvaloniaProperty.RegisterAttached<Control, FormFactor>("VisibleFrom", typeof(MillworkAdaptive), FormFactor.Compact);

    /// <summary>
    /// Hides a control in windows that are larger than this. <c>Compact</c> shows it on phones and in narrow windows only.
    /// </summary>
    public static readonly AttachedProperty<FormFactor> VisibleUpToProperty =
        AvaloniaProperty.RegisterAttached<Control, FormFactor>("VisibleUpTo", typeof(MillworkAdaptive), FormFactor.Expanded);

    /// <summary>Gets the smallest window <paramref name="control"/> is shown in.</summary>
    public static FormFactor GetVisibleFrom(Control control) => control.GetValue(VisibleFromProperty);
    /// <summary>Sets the smallest window <paramref name="control"/> is shown in.</summary>
    public static void SetVisibleFrom(Control control, FormFactor value) => control.SetValue(VisibleFromProperty, value);
    /// <summary>Gets the largest window <paramref name="control"/> is shown in.</summary>
    public static FormFactor GetVisibleUpTo(Control control) => control.GetValue(VisibleUpToProperty);
    /// <summary>Sets the largest window <paramref name="control"/> is shown in.</summary>
    public static void SetVisibleUpTo(Control control, FormFactor value) => control.SetValue(VisibleUpToProperty, value);

    private static readonly ConditionalWeakTable<Control, Hider> Hiders = [];

    private static void WatchVisibility()
    {
        void Watch(Control control, AvaloniaPropertyChangedEventArgs e) => Hiders.GetValue(control, c => new Hider(c)).Update();
        VisibleFromProperty.Changed.AddClassHandler<Control>(Watch);
        VisibleUpToProperty.Changed.AddClassHandler<Control>(Watch);
    }

    /// <summary>
    /// Hides one control while its window has the wrong size. It lays a value over <c>IsVisible</c> and takes it away
    /// again, so a value or a binding of the application is still there underneath.
    /// </summary>
    private sealed class Hider
    {
        private readonly Control _control;
        private readonly AdaptiveWatcher _watcher;
        private IDisposable? _hidden;

        public Hider(Control control)
        {
            _control = control; _watcher = new AdaptiveWatcher(control, Update);
            control.AttachedToVisualTree += (_, _) => { _watcher.Attach(); Update(); };
            control.DetachedFromVisualTree += (_, _) => _watcher.Detach();
            control.PropertyChanged += (_, e) => { if (AdaptiveWatcher.IsAdaptiveProperty(e.Property)) _watcher.Refresh(); };
            if (TopLevel.GetTopLevel(control) is not null) _watcher.Attach();
        }

        public void Update()
        {
            var size = ResolveFormFactor(_control); var isShown = size >= GetVisibleFrom(_control) && size <= GetVisibleUpTo(_control);
            if (isShown) { _hidden?.Dispose(); _hidden = null; }
            else _hidden ??= _control.SetValue(Visual.IsVisibleProperty, false, BindingPriority.Animation);
        }
    }
}
