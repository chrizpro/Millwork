using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace Gallery;

/// <summary>
/// The top of a desktop app: its menus, its name and the three window buttons. On a desktop they move, shrink and close
/// the window. In a browser there is no window, so they are only drawn.
/// </summary>
public sealed class TitleBar : Border
{
    public static readonly StyledProperty<string?> TitleProperty = AvaloniaProperty.Register<TitleBar, string?>(nameof(Title));
    public static readonly StyledProperty<object?> MenusProperty = AvaloniaProperty.Register<TitleBar, object?>(nameof(Menus));
    public static readonly StyledProperty<IBrush?> ForegroundProperty = Avalonia.Controls.Documents.TextElement.ForegroundProperty.AddOwner<TitleBar>();
    public string? Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    [Content] public object? Menus { get => GetValue(MenusProperty); set => SetValue(MenusProperty, value); }
    public IBrush? Foreground { get => GetValue(ForegroundProperty); set => SetValue(ForegroundProperty, value); }

    private readonly ContentPresenterHost _menus = new();
    private readonly TextBlock _title = new() { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 13, IsHitTestVisible = false };

    public TitleBar()
    {
        Height = 38; Background = Brushes.Transparent;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        foreach (var (mark, name, act) in new (string, string, Action<Window>)[] { ("M0,5.5 H11", "Minimize", w => w.WindowState = WindowState.Minimized), ("M.5,.5 H10.5 V10.5 H.5 Z", "Maximize", w => w.WindowState = w.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized), ("M.5,.5 L10.5,10.5 M10.5,.5 L.5,10.5", "Close", w => w.Close()) })
        {
            var shape = new Avalonia.Controls.Shapes.Path { Data = Geometry.Parse(mark), StrokeThickness = 1.1, Width = 11, Height = 11, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            shape.Bind(Avalonia.Controls.Shapes.Shape.StrokeProperty, this.GetObservable(ForegroundProperty));
            var button = new Border { Width = 44, Background = Brushes.Transparent, Child = shape }; Avalonia.Automation.AutomationProperties.SetName(button, name);
            button.PointerEntered += (_, _) => button.Background = name == "Close" ? new SolidColorBrush(Color.Parse("#D9372B")) : new SolidColorBrush(Color.FromArgb(38, 128, 128, 128)); button.PointerExited += (_, _) => button.Background = Brushes.Transparent;
            button.PointerPressed += (_, e) => { e.Handled = true; if (TopLevel.GetTopLevel(this) is Window window) act(window); };
            buttons.Children.Add(button);
        }
        Child = new Panel { Children = { _title, new Border { Child = _menus, HorizontalAlignment = HorizontalAlignment.Left }, buttons } };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TitleProperty) _title.Text = Title; else if (change.Property == MenusProperty) _menus.Content = Menus;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (TopLevel.GetTopLevel(this) is not Window window || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.ClickCount == 2) window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized; else window.BeginMoveDrag(e);
    }

    private sealed class ContentPresenterHost : ContentControl { protected override Type StyleKeyOverride => typeof(ContentControl); }
}
