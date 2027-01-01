using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Millwork.Adaptive;
using Millwork.Controls;
using Millwork.Playground.ViewModels;
using Millwork.Playground.Views;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>
/// Every example in the playground on a small phone: 360 wide and used with a finger. Nothing may stick out at the
/// side, and a finger that lands 20 pixels above or below the middle of a control must still reach it.
/// </summary>
public class PhoneWidthTests
{
    private const double Width = 360;

    [AvaloniaTheory]
    [InlineData(0)]
    [InlineData(1)]
    public void Every_example_fits_a_phone_and_a_finger(int half)
    {
        var problems = new List<string>();
        foreach (var route in new MainViewModel().Routes.Select(r => r.Route).Where((_, i) => i % 2 == half).ToList())
        {
            var model = new MainViewModel(); model.Navigate(route);
            // Taller than any page, so that all of it can be hit.
            var window = new Window { Width = Width, Height = 6000, Content = new MainView { DataContext = model } };
            MillworkAdaptive.SetInputMode(window, InputMode.Touch);
            window.Show();
            // Hit testing goes by the last frame that was drawn.
            for (var i = 0; i < 3; i++) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); }

            foreach (var control in window.GetVisualDescendants().OfType<Control>().Where(c => c.IsEffectivelyVisible && c.Bounds is { Width: > 0, Height: > 0 }))
            {
                var isTarget = control is { Focusable: true, IsEffectivelyEnabled: true, IsHitTestVisible: true } and not ScrollViewer and not SelectableTextBlock;
                if ((!isTarget && control is not TextBlock) || Frame(control, window) is not { } box || IsMeantToHide(control)) continue;
                var name = $"{route}: {Owner(control)?.GetType().Name} {control.GetType().Name}#{control.Name} {box}";

                if (box.X < -1 || box.Right > Width + 1 || CutOffBy(control, box, window) is not null) problems.Add("cut off, " + name);
                else if (isTarget && IsOurs(control) && box.Height < 43 && box.Bottom < window.Height - 50 && Misses(control, box, window)) problems.Add("too small for a finger, " + name);
            }
            window.Close();
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems.Take(40)));
    }

    private static Rect? Frame(Visual visual, Visual window) => visual.TransformToVisual(window) is { } matrix ? new Rect(visual.Bounds.Size).TransformToAABB(matrix) : null;
    private static Control? Owner(Control control) => control.GetVisualAncestors().OfType<Control>().FirstOrDefault(a => a.GetType().Namespace == "Millwork.Controls");

    // A closed drawer waits outside, and what scrolls sideways can be scrolled to.
    private static bool IsMeantToHide(Control control) =>
        control.GetVisualAncestors().Any(a => a is NavigationDrawer { IsOpen: false } || a is ScrollViewer s && s.Extent.Width > s.Viewport.Width + 1);

    private static Control? CutOffBy(Control control, Rect box, Window window) =>
        control.GetVisualAncestors().OfType<Control>().FirstOrDefault(a => a.ClipToBounds && a != window && Frame(a, window) is { } frame && (box.Right > frame.Right + 1 || box.X < frame.X - 1));

    // The controls of the option panel beside an example are the framework's. The total row of a grid is only read.
    private static bool IsOurs(Control control) =>
        (control.GetType().Namespace == "Millwork.Controls" || Owner(control) is not null) && !control.GetVisualAncestors().Any(a => a.GetType().Name == "DataGridSummaryCellsPresenter");

    private static bool Misses(Control control, Rect box, Window window)
    {
        bool Hits(double y) => window.InputHitTest(new Point(box.Center.X, box.Center.Y + y)) is Visual hit &&
            (hit == control || control.IsVisualAncestorOf(hit) || hit.GetSelfAndVisualAncestors().OfType<Control>().Any(a => a.Focusable && a is not ScrollViewer && a.IsVisualAncestorOf(control)));
        return !Hits(-20) || !Hits(0) || !Hits(20);
    }
}
