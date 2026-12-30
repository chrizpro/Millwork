using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using MenuItem = AvaloniaControls.Kit.Controls.MenuItem;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Navigation() =>
    [
        P<Breadcrumb>("CollapsedLabel", c => c.CollapsedLabel = "Hidden levels", Deep, see: s => s.Text()),
        P<Breadcrumb>("ExpandLabel", c => c.ExpandLabel = "Show the rest", Deep, see: s => s.All<BreadcrumbItem>().Select(Avalonia.Automation.AutomationProperties.GetName)),
        P<Breadcrumb>("Command", c => c.Command = new Notes(), Deep, s => s.Click("Home"), s => Calls(s.Control.Command)),
        P<Breadcrumb>("IsExpanded", c => c.IsExpanded = true, Deep, see: s => s.Text()),
        P<Breadcrumb>("MaxItems", c => c.MaxItems = 4, Deep, see: s => s.Text()),
        P<Breadcrumb>("ItemsAfterCollapse", c => c.ItemsAfterCollapse = 3, Deep, see: s => s.Text()),
        P<Breadcrumb>("ItemsBeforeCollapse", c => c.ItemsBeforeCollapse = 2, Deep, see: s => s.Text()),
        P<BreadcrumbItem>("CollapsedLabel", c => c.CollapsedLabel = "Hidden levels", make: () => Trail(3), see: s => s.Text()),
        R<BreadcrumbItem>("IsCurrent", c => c.IsCurrent, s => { var trail = (Breadcrumb)s.Control.Parent!; while (trail.Items[^1] != s.Control) trail.Items.RemoveAt(trail.Items.Count - 1); s.Settle(); }, make: () => Trail(0)),
        R<BreadcrumbItem>("IsEllipsis", c => c.IsEllipsis, s => { ((Breadcrumb)s.Control.Parent!).MaxItems = 3; s.Settle(); }, make: () => Trail(0)),

        P<Tabs>("ActivationMode", c => c.ActivationMode = TabActivationMode.Manual, when: s => s.Focus(s.All<Tab>().First()).Press(Key.Right), see: s => s.Control.SelectedIndex),
        P<Tabs>("CanSelectIndex", c => c.CanSelectIndex = _ => false, when: s => s.Click(s.All<Tab>().ElementAt(1)), see: s => s.Control.SelectedIndex),
        P<Tabs>("LoopFocus", c => c.LoopFocus = !c.LoopFocus, when: s => s.Focus(s.All<Tab>().First()).Press(Key.Left), see: s => s.Control.SelectedIndex),
        P<Tabs>("ShowHeaderScrollbar", c => c.ShowHeaderScrollbar = true, c => { c.IsFitted = false; for (var i = 0; i < 12; i++) c.Items.Add(new Tab { Header = "Another tab " + i }); }),
        P<BottomNavigation>("CanSelectIndex", c => c.CanSelectIndex = _ => false, when: s => s.Click(s.All<BottomNavigationItem>().ElementAt(1)), see: s => s.Control.SelectedIndex),
        P<BottomNavigation>("LabelPolicy", c => c.LabelPolicy = BottomNavigationLabelPolicy.Never, c => { c.ItemsSource = null; c.Items.Clear(); c.Items.Add(new BottomNavigationItem { Label = "Home" }); }, see: s => s.Text()),
        P<BottomNavigationItem>("LabelPolicy", c => c.LabelPolicy = BottomNavigationLabelPolicy.Never, c => c.Label = "Home", see: s => s.Text()),

        R<NavigationStack>("BackCommand", c => c.Depth, s => s.Control.BackCommand.Execute(null), c => c.Push("Second page")),
        R<NavigationStack>("CanGoBack", c => c.CanGoBack, s => s.Control.Push("Second page")),
        R<NavigationStack>("CurrentPage", c => c.CurrentPage, s => s.Control.Push("Second page")),
        R<NavigationStack>("Depth", c => c.Depth, s => s.Control.Push("Second page")),
        R<NavigationStack>("Pages", c => c.Pages, s => s.Control.Push("Second page")),
        P<NavigationStack>("NavigationGuard", c => c.NavigationGuard = _ => false, when: s => s.Control.Push("Second page"), see: s => s.Control.Depth),

        P<PageIndicator>("CanSelectIndex", c => c.CanSelectIndex = _ => false, when: s => s.Control.SelectIndex(2), see: s => s.Control.SelectedIndex),
        P<PageIndicator>("SelectedIndex", c => c.SelectedIndex = 3, c => c.Height = 40),
        P<PageIndicator>("Count", c => c.Count = 9, c => c.Height = 40),
        P<PageIndicator>("DotSize", c => c.DotSize = 18, c => c.Height = 40),
        P<PageIndicator>("Spacing", c => c.Spacing = 24, c => c.Height = 40),
        P<PageIndicator>("Mode", c => c.Mode = PageIndicatorMode.Progress, c => c.Height = 40),

        P<TopAppBar>("IsElevated", c => c.IsElevated = true, c => c.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top),
        P<TopAppBar>("ScrollSource", c => c.ScrollSource = (ScrollViewer)((StackPanel)c.Parent!).Children[1], c => c.ElevateOnScroll = true, make: Barred, when: ScrollPage, see: s => s.Control.IsElevated),
        P<TopAppBar>("ElevateOnScroll", c => c.ElevateOnScroll = true, c => { c.ElevateOnScroll = false; c.ScrollSource = (ScrollViewer)((StackPanel)c.Parent!).Children[1]; }, make: Barred, when: ScrollPage, see: s => s.Control.IsElevated),
        P<TopAppBar>("HideOnScroll", c => c.HideOnScroll = true, c => c.ScrollSource = (ScrollViewer)((StackPanel)c.Parent!).Children[1], make: Barred, when: ScrollPage),

        P<MenuItem>("IsDestructive", c => c.IsDestructive = true, make: () => new MenuItem { Header = "Delete" }, host: item => new Panel { Children = { item } }),
        R<MenuItem>("GestureText", c => c.GestureText, s => s.Control.InputGesture = new KeyGesture(Key.S, KeyModifiers.Control)),
    ];

    private static void Deep(Breadcrumb trail) { trail.ItemsSource = null; trail.Items.Clear(); foreach (var name in new[] { "Home", "Work", "Plans", "Autumn", "Budget", "Draft" }) trail.Items.Add(name); trail.MaxItems = 3; }
    private static BreadcrumbItem Trail(int maxItems)
    {
        var second = new BreadcrumbItem { Content = "Work" };
        _ = new Breadcrumb { MaxItems = maxItems, Items = { new BreadcrumbItem { Content = "Home" }, second, new BreadcrumbItem { Content = "Plans" }, new BreadcrumbItem { Content = "Autumn" }, new BreadcrumbItem { Content = "Draft" } } };
        return second;
    }

    private static TopAppBar Barred()
    {
        var bar = new TopAppBar { Content = "Title" };
        _ = new StackPanel { Children = { bar, new ScrollViewer { Height = 200, Content = new Border { Height = 2000 } } } };
        return bar;
    }

    private static void ScrollPage(Scene<TopAppBar> scene)
    {
        var scroll = scene.All<ScrollViewer>().First(v => v.Height == 200);
        scroll.Offset = new Vector(0, 100); scene.Settle();
        scroll.Offset = new Vector(0, 300); scene.Settle();
    }
}
