using System.Reflection;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Millwork.Controls;
using Millwork.Themes;
using Harbor.Orders;
using Xunit;
using Button = Millwork.Controls.Button;

namespace Millwork.Inspector.Tests;

/// <summary>
/// The pictures of the Inspector in the documentation: the real windows, attached to a small order screen.
/// Written to docs/public/snapshots, so they change when the Inspector does.
/// </summary>
public class DocsFigures
{
    private static (Window App, InspectorWindow Inspector) Open(string theme, InspectorOptions? options = null)
    {
        var theming = new MillworkTheme();
        Application.Current!.Styles.Add(theming);
        var order = new OrderViewModel();
        var note = new TextField { Name = "Note", Label = "Delivery note", [!TextField.TextProperty] = new Binding(nameof(OrderViewModel.Note)) { Mode = BindingMode.TwoWay } };
        var terms = new Millwork.Controls.CheckBox { Name = "Terms", Content = "I accept the terms of sale", [!ToggleButton.IsCheckedProperty] = new Binding(nameof(OrderViewModel.TermsAccepted)) { Mode = BindingMode.TwoWay } };
        var place = new Button { Name = "PlaceOrder", Content = "Place order", [!InputElement.IsEnabledProperty] = new Binding(nameof(OrderViewModel.CanPlaceOrder)) };
        var card = new Card
        {
            Name = "Order", Title = "Order HB-2041", Subtitle = "3 items · $148.50", Margin = new Thickness(24),
            Content = new StackPanel { Spacing = 16, Children = { note, terms, place } },
        };
        var app = new Window { Title = "Harbor orders", Width = 460, Height = 380, DataContext = order, Content = card, RequestedThemeVariant = theme == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light };
        app.Closed += (_, _) => Application.Current!.Styles.Remove(theming);
        Sharpen(app);
        app[!Avalonia.Controls.Primitives.TemplatedControl.BackgroundProperty] = new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("MillworkBrushSurface");
        app.Show();
        app.OpenInspector(options);
        var inspector = app.OwnedWindows.OfType<InspectorWindow>().Single();
        inspector.Width = 1120;
        inspector.Height = 760;
        Settle();
        return (app, inspector);
    }

    /// <summary>
    /// The headless window draws at a scale of 1 and offers no way to change it. A window captured as it is on
    /// screen (the layout overlay lives in its adorner layer, which RenderTargetBitmap misplaces) needs 2.
    /// </summary>
    private static void Sharpen(Window window)
    {
        var platform = typeof(TopLevel).GetProperty("PlatformImpl", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(window)!;
        platform.GetType().GetField("<RenderScaling>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(platform, 2d);
        var changed = platform.GetType().GetProperty("ScalingChanged")!.GetValue(platform) as Action<double>;
        changed?.Invoke(2);
    }

    private static void Settle(int milliseconds = 60)
    {
        var until = DateTime.UtcNow.AddMilliseconds(milliseconds);
        do
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Thread.Sleep(10);
        } while (DateTime.UtcNow < until);
        Dispatcher.UIThread.RunJobs();
    }

    private static T Find<T>(Visual root, Func<T, bool> match) where T : Visual => root.GetVisualDescendants().OfType<T>().First(match);
    private static T Named<T>(Visual root, string name) where T : Control => Find<T>(root, control => AutomationProperties.GetName(control) == name);

    private static void Select(InspectorWindow inspector, Control control)
    {
        var tree = Find<TreeView>(inspector, _ => true);
        IEnumerable<ControlNode> Walk(IEnumerable<ControlNode> nodes) => nodes.SelectMany(node => Walk(node.Children).Prepend(node));
        for (var pass = 0; pass < 8; pass++)
        {
            foreach (var item in tree.GetVisualDescendants().OfType<TreeViewItem>()) item.IsExpanded = true;
            Dispatcher.UIThread.RunJobs();
        }
        tree.SelectedItem = Walk(tree.Items.OfType<ControlNode>()).First(node => node.Control == control);
        Settle();
    }

    private static void Tab(InspectorWindow inspector, string header)
    {
        Find<TabItem>(inspector, tab => Equals(tab.Header, header)).IsSelected = true;
        Settle();
    }

    private static void Save(Window window, string name, string theme)
    {
        Settle();
        if (window is not InspectorWindow && window.Owner is null)
        {
            using var frame = window.CaptureRenderedFrame()!;
            frame.Save(Target(name, theme));
            return;
        }
        var size = window.ClientSize;
        using var bitmap = new RenderTargetBitmap(new PixelSize((int)(size.Width * 2), (int)(size.Height * 2)), new Vector(192, 192));
        bitmap.Render(window);
        bitmap.Save(Target(name, theme));
    }

    private static string Target(string name, string theme)
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "docs", "index.md"))) folder = folder.Parent;
        // Not in the repository, so a fresh copy of it does not have the folder.
        var snapshots = Directory.CreateDirectory(Path.Combine(folder!.FullName, "docs", "public", "snapshots"));
        return Path.Combine(snapshots.FullName, $"inspector-{name}-{theme.ToLowerInvariant()}.png");
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Properties_figure(string theme)
    {
        var (app, inspector) = Open(theme);
        try
        {
            Select(inspector, Find<Button>(app, button => button.Name == "PlaceOrder"));
            var properties = Find<ListBox>(inspector, list => list.Items.OfType<InspectedProperty>().Any());
            Named<TextBox>(inspector, "Filter properties or state").Text = "en";
            Settle();
            properties.SelectedItem = properties.Items.OfType<InspectedProperty>().First(property => property.Name == "IsEnabled");
            Find<Expander>(inspector, _ => true).IsExpanded = true;
            Settle(300);
            Save(inspector, "properties", theme);
        }
        finally { app.Close(); }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Pick_figure(string theme)
    {
        var (app, inspector) = Open(theme);
        try
        {
            Find<ToggleButton>(inspector, toggle => Equals(toggle.Content, "Layout overlay") || Equals(toggle.Content, "Layout Overlay")).IsChecked = true;
            Select(inspector, Find<Card>(app, _ => true));
            Save(app, "overlay", theme);
        }
        finally { app.Close(); }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void State_figure(string theme)
    {
        var (app, inspector) = Open(theme);
        try
        {
            Select(inspector, Find<Card>(app, _ => true));
            Tab(inspector, "DataContext");
            var state = Find<ListBox>(inspector, list => list.Items.OfType<StateValue>().Any());
            state.SelectedItem = state.Items.OfType<StateValue>().First(value => value.Name == "Customer");
            Settle();
            Find<Avalonia.Controls.Button>(inspector, button => Equals(button.Content, "Open") && button.IsVisible).RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Settle();
            state.SelectedItem = state.Items.OfType<StateValue>().First(value => value.Name == "Orders");
            Save(inspector, "state", theme);
        }
        finally { app.Close(); }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Styles_figure(string theme)
    {
        var (app, inspector) = Open(theme);
        try
        {
            ((OrderViewModel)app.DataContext!).TermsAccepted = true;
            Select(inspector, Find<Button>(app, button => button.Name == "PlaceOrder"));
            Tab(inspector, "Styles");
            Find<ToggleButton>(inspector, toggle => Equals(toggle.Content, ":pointerover")).IsChecked = true;
            Save(inspector, "styles", theme);
        }
        finally { app.Close(); }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Timeline_figure(string theme)
    {
        var (app, inspector) = Open(theme);
        try
        {
            var place = Find<Button>(app, button => button.Name == "PlaceOrder");
            Select(inspector, place);
            Named<ListBox>(inspector, "Event timeline");
            var terms = Find<Millwork.Controls.CheckBox>(app, _ => true);
            var point = terms.TranslatePoint(new Point(12, terms.Bounds.Height / 2), app)!.Value;
            app.MouseMove(point);
            app.MouseDown(point, MouseButton.Left);
            app.MouseUp(point, MouseButton.Left);
            Settle(400);
            var events = Named<ListBox>(inspector, "Event timeline");
            events.SelectedItem = events.Items.OfType<InspectionChange>().LastOrDefault(change => change.Property.Contains("IsEnabled")) ?? events.Items[^1];
            var layout = Find<Grid>(inspector, grid => grid.RowDefinitions.Count == 5);
            layout.RowDefinitions[1].Height = new GridLength(1, GridUnitType.Star);
            layout.RowDefinitions[3].Height = new GridLength(260);
            Settle();
            Save(inspector, "timeline", theme);
        }
        finally { app.Close(); }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public async Task Network_figure(string theme)
    {
        var mocks = new InspectorHttpMocks();
        var (app, inspector) = Open(theme, new InspectorOptions { HttpMocks = mocks });
        try
        {
            mocks.SetRules("""
                [{"method":"GET","url":"https://api.harbor.test/orders/HB-2041","status":200,"body":{"total":148.5}},
                 {"method":"POST","url":"https://api.harbor.test/orders","sequence":[{"status":503},{"status":201,"body":{"id":"HB-2042"}}]},
                 {"method":"GET","url":"https://api.harbor.test/customers/*","status":404}]
                """);
            using var client = new HttpClient(mocks.CreateHandler());
            await client.GetAsync("https://api.harbor.test/orders/HB-2041");
            await client.PostAsync("https://api.harbor.test/orders", new StringContent("{}"));
            await client.PostAsync("https://api.harbor.test/orders", new StringContent("{}"));
            await client.GetAsync("https://api.harbor.test/customers/17");
            Settle();
            Find<Avalonia.Controls.Button>(inspector, button => Equals(button.Content, "Network")).RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Settle();
            var network = inspector.OwnedWindows.Single();
            network.Height = 420;
            Save(network, "network", theme);
        }
        finally { app.Close(); }
    }

    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Diagnostics_figure(string theme)
    {
        var (app, inspector) = Open(theme);
        try
        {
            Select(inspector, Find<Button>(app, button => button.Name == "PlaceOrder"));
            Find<Avalonia.Controls.Button>(inspector, button => Equals(button.Content, "Diagnostics")).RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Settle();
            var diagnostics = inspector.OwnedWindows.Single();
            Find<Avalonia.Controls.Button>(diagnostics, button => Equals(button.Content, "Inspect bindings")).RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
            Settle(200);
            Save(diagnostics, "diagnostics", theme);
        }
        finally { app.Close(); }
    }
}
