using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Millwork.Controls;

// Applies a CanSelectIndex predicate to taps and keys. The base selectors pick an item without asking
// anyone, so a refused press is stopped before it reaches them. Tapped is still raised for it.
internal static class SelectionPolicy
{
    public static void Install(SelectingItemsControl owner, Func<Func<int, bool>?> policy)
    {
        IPointer? refused = null;
        owner.AddHandler(InputElement.PointerPressedEvent, (_, e) =>
        {
            refused = null;
            if (policy() is not { } allows || IndexAt(owner, e.Source) is not (>= 0 and var index) || allows(index)) return;
            refused = e.Pointer;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
        // Touch selects on release rather than on press.
        owner.AddHandler(InputElement.PointerReleasedEvent, (_, e) =>
        {
            if (refused is null || refused != e.Pointer) return;
            refused = null;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    /// <summary>
    /// The same, plus arrow keys, Home, End, Space and Enter, which step over a refused item. ListBox has arrow keys of
    /// its own only for a panel that can say what is next to what, and the UniformGrid these controls use cannot.
    /// </summary>
    public static void Install(SelectingItemsControl owner, Func<Func<int, bool>?> policy, Func<int, bool> select)
    {
        Install(owner, policy);
        InstallKeys(owner, policy, select);
    }

    public static void InstallKeys(SelectingItemsControl owner, Func<Func<int, bool>?> policy, Func<int, bool> select) =>
        owner.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            if (e.KeyModifiers != KeyModifiers.None || IndexAt(owner, e.Source) is not (>= 0 and var from)) return;
            var allows = policy() ?? (_ => true);
            var several = owner is ListBox list && (list.SelectionMode & (SelectionMode.Multiple | SelectionMode.Toggle)) != 0;
            if (e.Key is Key.Space or Key.Enter)
            {
                if (several && allows(from)) return; // ListBox adds it to the others, or takes it away.
                if (!several) select(from);
                e.Handled = true;
                return;
            }

            var forward = owner.FlowDirection == Avalonia.Media.FlowDirection.RightToLeft ? Key.Left : Key.Right;
            var (start, step) = e.Key switch
            {
                Key.Home => (0, 1),
                Key.End => (owner.ItemCount - 1, -1),
                Key.Down => (from + 1, 1),
                Key.Up => (from - 1, -1),
                Key.Left or Key.Right when e.Key == forward => (from + 1, 1),
                Key.Left or Key.Right => (from - 1, -1),
                _ => (0, 0),
            };
            if (step == 0) return;
            e.Handled = true;
            for (var next = start; next >= 0 && next < owner.ItemCount; next += step)
            {
                if (owner.ContainerFromIndex(next) is not { IsEffectivelyEnabled: true } container || !allows(next)) continue;
                container.Focus(NavigationMethod.Directional);
                if (!several) select(next); // With several, the arrows only move, and Space chooses.
                break;
            }
        }, RoutingStrategies.Tunnel);

    // The item under the pointer, or -1. A button inside an item keeps its own press.
    private static int IndexAt(SelectingItemsControl owner, object? source)
    {
        foreach (var visual in (source as Visual)?.GetSelfAndVisualAncestors() ?? [])
        {
            if (visual == owner || visual is Avalonia.Controls.Button) return -1;
            if (visual is Control control && owner.IndexFromContainer(control) is >= 0 and var index) return index;
        }
        return -1;
    }
}
