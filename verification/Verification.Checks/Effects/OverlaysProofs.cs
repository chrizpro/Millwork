using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Button = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Overlays() =>
    [
        P<Dialog>("IsOpen", c => c.IsOpen = true, see: s => s.Shows("PART_Surface")),
        P<Dialog>("Title", c => c.Title = "Another title", when: Open, see: s => s.Text()),
        P<Dialog>("Header", c => c.Header = Mark(), when: Open, see: s => s.Text()),
        P<Dialog>("HeaderTemplate", c => c.HeaderTemplate = Marked(), c => c.Header = "head", Open, s => s.Text()),
        P<Dialog>("Footer", c => c.Footer = Mark(), when: Open, see: s => s.Text()),
        P<Dialog>("FooterTemplate", c => c.FooterTemplate = Marked(), c => c.Footer = "foot", Open, s => s.Text()),
        P<Dialog>("IsDismissible", c => c.IsDismissible = !c.IsDismissible, when: s => { Open(s); s.Press(Key.Escape); }, see: s => s.Control.IsOpen),
        P<Dialog>("CloseOnEscape", c => c.CloseOnEscape = !c.CloseOnEscape, c => c.IsDismissible = true, s => { Open(s); s.Press(Key.Escape); }, s => s.Control.IsOpen),
        P<Dialog>("CloseOnScrim", c => c.CloseOnScrim = !c.CloseOnScrim, c => c.IsDismissible = true, s => { Open(s); s.ClickAt(new Point(4, 4)); }, s => s.Control.IsOpen),
        P<Dialog>("ShowCloseButton", c => c.ShowCloseButton = !c.ShowCloseButton, c => c.IsDismissible = true, Open, s => s.Shows("PART_CloseButton")),
        P<Dialog>("Size", c => c.Size = DialogSize.Small, c => c.IsFullWidth = true, s => { s.Window.Width = 1200; s.Settle(); Open(s); }, Surface),
        P<Dialog>("Placement", c => c.Placement = DialogPlacement.Bottom, when: Open, see: Surface),
        P<Dialog>("ScrimBrush", c => c.ScrimBrush = Brushes.Magenta, when: Open),
        P<Dialog>("IsFullWidth", c => c.IsFullWidth = !c.IsFullWidth, when: s => { s.Window.Width = 1200; s.Settle(); Open(s); }, see: Surface),
        P<Dialog>("IsFullScreen", c => c.IsFullScreen = true, when: Open, see: Surface),
        P<Dialog>("SurfaceMaxWidth", c => c.SurfaceMaxWidth = 240, when: Open, see: Surface),
        P<Dialog>("SurfaceMaxHeight", c => c.SurfaceMaxHeight = 90, when: Open, see: Surface),
        R<Dialog>("EffectiveSurfaceMaxWidth", c => c.EffectiveSurfaceMaxWidth, s => s.Control.SurfaceMaxWidth = 240),
        R<Dialog>("CloseCommand", c => c.IsOpen, s => { s.Control.CloseCommand.Execute(null); s.Settle(); }, c => c.IsOpen = true),
        P<Dialog>("InitialFocusControl", c => c.InitialFocusControl = Named(c, "Second"), TwoButtons, Open, s => s.Focused()),
        P<Dialog>("FinalFocusControl", c => c.FinalFocusControl = Outside(c), make: Beside<Dialog>, when: s => { Open(s); s.Control.Close(); s.Settle(); }, see: s => s.Focused()),
        P<Dialog>("RestoreFocus", c => c.RestoreFocus = !c.RestoreFocus, make: Beside<Dialog>, when: s => { s.Focus(Outside(s.Control)); Open(s); s.Control.Close(); s.Settle(); }, see: s => s.Focused()),
        P<Dialog>("TrapFocus", c => c.TrapFocus = !c.TrapFocus, TwoButtons, make: Beside<Dialog>, when: s => { Open(s); for (var i = 0; i < 6; i++) { s.Press(Key.Tab); s.Note(Inside(s.Control, s)); } }, see: s => s.Notes),

        P<Sheet>("IsOpen", c => c.IsOpen = true, see: s => s.Shows("PART_Panel")),
        P<Sheet>("IsDismissable", c => c.IsDismissable = !c.IsDismissable, when: s => { Open(s); s.Press(Key.Escape); }, see: s => s.Control.IsOpen),
        P<Sheet>("InitialFocusControl", c => c.InitialFocusControl = Named(c, "Second"), TwoButtons, Open, s => s.Focused(), only: "Sheet ActionSheet"),
        P<Sheet>("InitialFocusControl", c => c.InitialFocusControl = Named(c, "Second"), make: Beside<SelectionSheet>, when: Open, see: s => s.Focused(), only: "SelectionSheet"),
        P<Sheet>("FinalFocusControl", c => c.FinalFocusControl = Outside(c), make: Beside<Sheet>, when: s => { Open(s); s.Control.Close(); s.Settle(); }, see: s => s.Focused()),
        P<Sheet>("RestoreFocus", c => c.RestoreFocus = !c.RestoreFocus, make: Beside<Sheet>, when: s => { s.Focus(Outside(s.Control)); Open(s); s.Control.Close(); s.Settle(); }, see: s => s.Focused()),
        P<Sheet>("TrapFocus", c => c.TrapFocus = !c.TrapFocus, TwoButtons, make: Beside<Sheet>, when: s => { Open(s); for (var i = 0; i < 6; i++) { s.Press(Key.Tab); s.Note(Inside(s.Control, s)); } }, see: s => s.Notes),
        P<ActionSheetItem>("StaysOpen", c => c.StaysOpen = true, make: InSheet, when: s => { SheetOf(s.Control).IsOpen = true; s.Settle(); s.Click(s.Control); }, see: s => SheetOf(s.Control).IsOpen),

        P<SelectionSheet>("ItemsSource", c => c.ItemsSource = new[] { "Kiwi", "Plum" }, make: () => new SelectionSheet { Title = "Pick" }, when: Open, see: s => s.Text()),
        P<SelectionSheet>("ItemTemplate", c => c.ItemTemplate = Marked(), c => c.ItemsSource = new[] { "Kiwi", "Plum" }, make: () => new SelectionSheet { Title = "Pick" }, when: Open, see: s => s.Text()),
        P<SelectionSheet>("SelectedItem", c => c.SelectedItem = "Plum", c => c.ItemsSource = new[] { "Kiwi", "Plum" }, make: () => new SelectionSheet { Title = "Pick" }, when: Open),

        P<NavigationDrawer>("Drawer", c => c.Drawer = Mark(), when: s => { s.Control.Open(); s.Settle(); }, see: s => s.Text()),
        P<NavigationDrawer>("DrawerTemplate", c => c.DrawerTemplate = Marked(), c => c.Drawer = "menu", s => { s.Control.Open(); s.Settle(); }, s => s.Text()),
        P<NavigationDrawer>("DrawerWidth", c => c.DrawerWidth = 150, Drawn, s => s.Control.Open()),
        P<NavigationDrawer>("DrawerHeight", c => c.DrawerHeight = 90, c => { Drawn(c); c.Placement = Dock.Top; }, s => s.Control.Open()),
        P<NavigationDrawer>("Placement", c => c.Placement = Dock.Right, Drawn, s => s.Control.Open()),
        P<NavigationDrawer>("Mode", c => c.Mode = NavigationDrawerMode.Persistent, Drawn, s => s.Control.Open()),
        P<NavigationDrawer>("RailContent", c => c.RailContent = Mark("R"), c => { Drawn(c); c.Mode = NavigationDrawerMode.Rail; }, see: s => s.Text()),
        P<NavigationDrawer>("RailSize", c => c.RailSize = 110, c => { Drawn(c); c.RailContent = Mark("R"); c.Mode = NavigationDrawerMode.Rail; }),
        P<NavigationDrawer>("ResponsiveBreakpoint", c => c.ResponsiveBreakpoint = 900, c => { Drawn(c); c.Mode = NavigationDrawerMode.Permanent; }),
        P<NavigationDrawer>("EnableSwipe", c => c.EnableSwipe = true, Drawn, s => s.Drag(new Point(8, 200), new Point(200, 200)), s => s.Control.IsOpen),
        P<NavigationDrawer>("IsDismissable", c => c.IsDismissable = !c.IsDismissable, Drawn, s => { s.Control.Open(); s.Settle(); s.Press(Key.Escape); }, s => s.Control.IsOpen),
        R<NavigationDrawer>("OpenCommand", c => c.IsOpen, s => s.Control.OpenCommand.Execute(null), Drawn),
        R<NavigationDrawer>("CloseCommand", c => c.IsOpen, s => s.Control.CloseCommand.Execute(null), c => { Drawn(c); c.IsOpen = true; }),
        P<NavigationDrawer>("InitialFocusControl", c => c.InitialFocusControl = ((StackPanel)c.Drawer!).Children[1] as Control, Drawn, s => { s.Control.Open(); s.Settle(); }, s => s.Focused()),
        P<NavigationDrawer>("FinalFocusControl", c => c.FinalFocusControl = ((StackPanel)c.Content!).Children[1] as Control, Drawn, s => { s.Control.Open(); s.Settle(); s.Control.Close(); s.Settle(); }, s => s.Focused()),
        P<NavigationDrawer>("RestoreFocus", c => c.RestoreFocus = !c.RestoreFocus, Drawn, s => { s.Focus((InputElement)((StackPanel)s.Control.Content!).Children[0]); s.Control.Open(); s.Settle(); s.Control.Close(); s.Settle(); }, s => s.Focused()),
        P<NavigationDrawer>("TrapFocus", c => c.TrapFocus = !c.TrapFocus, Drawn, s => { s.Control.Open(); s.Settle(); s.Press(Key.Tab, Key.Tab, Key.Tab); }, s => s.Focused()),

        P<ToastHost>("CanShowToast", c => c.CanShowToast = _ => false, when: s => { s.Control.Show("Saved"); s.Settle(); }, see: s => s.Control.ItemCount),
        P<ToastHost>("Duration", c => c.Duration = TimeSpan.FromMilliseconds(80), when: s => { s.Control.Show("Saved"); s.Wait(500); }, see: s => s.Control.ItemCount),
        P<ToastHost>("MaxVisible", c => c.MaxVisible = 1, when: s => { s.Control.Show("One"); s.Control.Show("Two"); s.Settle(); }, see: s => s.Control.ItemCount),
        P<ToastHost>("PauseOnPointerOver", c => c.PauseOnPointerOver = !c.PauseOnPointerOver, c => c.Duration = TimeSpan.FromMilliseconds(500), s => { s.Control.Show("Saved"); s.Settle(100); s.Hover(s.All<ToastItem>().First()); s.Wait(900); }, s => s.Control.ItemCount),
        R<ToastHost>("PendingCount", c => c.PendingCount, s => { for (var i = 0; i < 9; i++) s.Control.Show("Toast " + i); }),
        P<ToastItem>("Severity", c => c.Severity = AlertSeverity.Error, c => c.VerticalAlignment = VerticalAlignment.Top),
        R<ToastItem>("Lifetime", c => c.Lifetime, s => { }, make: () => new ToastItem()),
    ];

    private static void Open(Scene<Dialog> scene) { scene.Control.Open(); scene.Settle(); }
    private static void Open<T>(Scene<T> scene) where T : Sheet { scene.Control.Open(); scene.Settle(); }
    private static object? Surface(Scene<Dialog> scene) { var box = scene.BoundsOf(scene.Part("PART_Surface")); return new Rect(Math.Round(box.X), Math.Round(box.Y), Math.Round(box.Width), Math.Round(box.Height)); }
    private static StackPanel Buttons(string prefix) => new() { Children = { new Button { Name = prefix + "First", Content = "One" }, new Button { Name = prefix + "Second", Content = "Two" } } };
    private static void TwoButtons(ContentControl surface) => surface.Content = Buttons("");
    private static Control Named(ContentControl surface, string name) => (Control)((StackPanel)surface.Content!).Children.First(c => c.Name == name);

    /// <summary>An overlay on a page that has a button of its own.</summary>
    private static T Beside<T>() where T : ContentControl, new()
    {
        var overlay = new T();
        TwoButtons(overlay);
        _ = new Panel { Children = { new Button { Name = "Page", Content = "Page", VerticalAlignment = VerticalAlignment.Top }, overlay } };
        return overlay;
    }
    private static Button Outside(Control overlay) => (Button)((Panel)overlay.Parent!).Children[0];
    private static object? Inside<T>(Control overlay, Scene<T> scene) where T : class => scene.Focused() == "Page" ? "the page" : "the overlay";

    private static ActionSheetItem InSheet()
    {
        var item = new ActionSheetItem { Content = "Keep going" };
        _ = new Panel { Children = { new ActionSheet { Content = new StackPanel { Children = { item } } } } };
        return item;
    }
    private static ActionSheet SheetOf(ActionSheetItem item) => (ActionSheet)item.Parent!.Parent!;
    private static void Drawn(NavigationDrawer drawer) { drawer.Drawer = Buttons("Drawer"); drawer.Content = Buttons("Page"); }
}
