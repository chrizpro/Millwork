using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;

namespace AvaloniaControls.Verification.Effects;

/// <summary>Every written proof. Each file in this folder covers one family of controls.</summary>
public static partial class Proofs
{
    private static IReadOnlyList<Proof>? _all;
    public static IReadOnlyList<Proof> All => _all ??=
        [.. Charts(), .. Gauges(), .. Buttons(), .. Fields(), .. Dates(), .. Containers(), .. Collections(), .. Grids(), .. Overlays(), .. Navigation(), .. Forms()];

    /// <summary>The steps in <paramref name="when"/> end differently with the property set. Without <paramref name="see"/>, the picture is compared.</summary>
    private static Proof<T> P<T>(string property, Action<T> set, Action<T>? given = null, Action<Scene<T>>? when = null,
        Func<Scene<T>, object?>? see = null, Func<T>? make = null, string? beforeOnly = null, string? only = null, bool motion = false, Func<T, Control>? host = null) where T : class =>
        new(property) { Set = set, Given = given, When = when, See = see, Make = make, OnlyBeforeLoad = beforeOnly, Only = only, Motion = motion, Host = host };

    /// <summary>The value the control reports changes after the steps in <paramref name="when"/>.</summary>
    private static Report<T> R<T>(string property, Func<T, object?> see, Action<Scene<T>> when, Action<T>? given = null, Func<T>? make = null, string? only = null) where T : class =>
        new(property) { See = see, When = when, Given = given, Make = make, Only = only };

    /// <summary>A template that marks what it draws, so its use shows in the picture and in the text.</summary>
    private static FuncDataTemplate<object> Marked() => new((item, _) => new TextBlock { Text = "◆ " + item, Foreground = Brushes.Magenta }, true);

    private static TextBlock Mark(string text = "◆ mark") => new() { Text = text, Foreground = Brushes.Magenta };

    private static readonly DateTimeOffset Day = new(2026, 10, 14, 0, 0, 0, TimeSpan.Zero);

    /// <summary>A command that writes what it was given into the scene's notes.</summary>
    private sealed class Notes : ICommand
    {
        public List<object?> Calls { get; } = [];
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => Calls.Add(parameter);
    }

    private static string Calls(ICommand? command) => command is Notes notes ? $"{notes.Calls.Count} {string.Join(',', notes.Calls)}" : "no command";
}
