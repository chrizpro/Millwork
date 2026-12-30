using Avalonia.Controls;

namespace AvaloniaControls.Verification.Effects;

/// <summary>
/// Shows that one property matters: the same steps are run without it, with it set before the control
/// loads, and with it set after. The first must differ from the other two, and those two must agree.
/// </summary>
public abstract record Proof(Type Owner, string Property)
{
    /// <summary>Set when a value given after load is not meant to act like one given before. Says why.</summary>
    public string? OnlyBeforeLoad { get; init; }
    /// <summary>A proof for the named component only, when a derived one behaves differently.</summary>
    public string? Only { get; init; }
    public abstract string? Check(ComponentDefinition component);
    public bool Covers(ComponentDefinition component, string property) =>
        property == Property && (Only is null ? Owner.IsAssignableFrom(component.Type) : Only.Split(' ').Contains(component.Name));
}

public sealed record Proof<T>(string Name) : Proof(typeof(T), Name) where T : class
{
    public Func<T>? Make { get; init; }
    public Action<T>? Given { get; init; }
    public required Action<T> Set { get; init; }
    public Action<Scene<T>>? When { get; init; }
    public Func<Scene<T>, object?>? See { get; init; }
    public bool Motion { get; init; }
    /// <summary>What the window shows instead of the control, for one that attaches itself to something else.</summary>
    public Func<T, Control>? Host { get; init; }

    public override string? Check(ComponentDefinition component)
    {
        var without = Observe(component, Moment.Never);
        var before = Observe(component, Moment.BeforeLoad);
        Keep(component, "without", without); Keep(component, "before", before);
        if (Same(without, before)) return $"has no effect: {Show(before)} with and without it.";
        if (OnlyBeforeLoad is not null) return null;
        var after = Observe(component, Moment.AfterLoad);
        Keep(component, "after", after);
        return Same(before, after) || before is Picture x && after is Picture y && y.Matches(x, (Picture)without!) ? null : $"differs when set after load: {Show(after)} instead of {Show(before)}{(Same(without, after) ? " (ignored)" : "")}.";
    }

    // EFFECT_PICTURES=<folder> keeps what each proof saw.
    private void Keep(ComponentDefinition component, string moment, object? seen)
    {
        if (seen is Picture picture && Environment.GetEnvironmentVariable("EFFECT_PICTURES") is { Length: > 0 } folder)
            picture.Save(Path.Combine(folder, $"{component.Name}.{Property}-{moment}.png"));
    }

    private object? Observe(ComponentDefinition component, Moment moment) => Stage.Run(
        Make is not null ? Make() : (T)component.Create(), Motion,
        host: Host,
        prepare: control => { Given?.Invoke(control); if (moment == Moment.BeforeLoad) Set(control); },
        act: scene =>
        {
            scene.Settle();
            if (moment == Moment.AfterLoad) { Set(scene.Control); scene.Settle(); }
            When?.Invoke(scene);
            if (!Motion) scene.Settle();
            var seen = See is null ? scene.Picture() : See(scene);
            if (seen is not Picture && Environment.GetEnvironmentVariable("EFFECT_PICTURES") is { Length: > 0 }) Keep(component, moment switch { Moment.Never => "without", Moment.BeforeLoad => "before", _ => "after" }, scene.Picture());
            return seen;
        });

    internal static bool Same(object? a, object? b) => a is Picture x && b is Picture y ? x.LooksLike(y) : Show(a) == Show(b);
    internal static string Show(object? value) => value switch
    {
        null => "null",
        string text => $"“{(text.Length > 160 ? text[..160] + "…" : text)}”",
        IFormattable number => number.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
        System.Collections.IEnumerable list => "[" + string.Join(", ", list.Cast<object?>().Select(Show)) + "]",
        _ => value.ToString() ?? "null",
    };

    private enum Moment { Never, BeforeLoad, AfterLoad }
}

/// <summary>Shows that a value the control reports follows what happens to it.</summary>
public sealed record Report<T>(string Name) : Proof(typeof(T), Name) where T : class
{
    public Func<T>? Make { get; init; }
    public Action<T>? Given { get; init; }
    public required Action<Scene<T>> When { get; init; }
    public required Func<T, object?> See { get; init; }
    public bool Transient { get; init; }

    public override string? Check(ComponentDefinition component)
    {
        string? result = null;
        Stage.Run(Make is not null ? Make() : (T)component.Create(), false, c => Given?.Invoke(c), scene =>
        {
            scene.Settle();
            var first = Proof<T>.Show(See(scene.Control));
            When(scene);
            if (!Transient) scene.Settle();
            var second = Proof<T>.Show(See(scene.Control));
            if (first == second) result = $"does not follow the control: still {first}.";
            return null;
        });
        return result;
    }
}

internal static class Stage
{
    public static object? Run<T>(T control, bool motion, Action<T> prepare, Func<Scene<T>, object?> act, Func<T, Control>? host = null) where T : class
    {
        var window = new Window { Width = 520, Height = 420, SystemDecorations = SystemDecorations.None, Background = Avalonia.Media.Brushes.White };
        global::AvaloniaControls.Kit.KitPreferences.SetReduceMotion(window, !motion);
        try
        {
            prepare(control);
            window.Content = host is not null ? host(control) : control is Control visual
                ? new Grid { Children = { visual.Parent is null ? SampleHost.Wrap(visual) : (Control)Root(visual) } }
                : new Button { Content = "Anchor" };
            window.Show();
            return act(new Scene<T>(control, window));
        }
        finally
        {
            if (control is global::AvaloniaControls.Kit.Controls.Sheet sheet) sheet.IsOpen = false;
            if (control is global::AvaloniaControls.Kit.Controls.Dialog dialog) dialog.IsOpen = false;
            window.Close();
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        }
    }

    private static object Root(Control control) { while (control.Parent is Control parent) control = parent; return control; }
}
