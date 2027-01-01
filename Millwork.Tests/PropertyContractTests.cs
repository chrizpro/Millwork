using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using MillworkButton = Millwork.Controls.Button;

namespace Millwork.Tests;

/// <summary>
/// Every control draws the box properties it inherits (<c>Background</c>, <c>BorderBrush</c>,
/// <c>BorderThickness</c>, <c>CornerRadius</c>, <c>Padding</c>) on its main surface, in every
/// variant. Variants only supply defaults, so a value set by the application wins.
/// </summary>
public class PropertyContractTests
{
    private static readonly IBrush Marker = new SolidColorBrush(Colors.Lime);

    private sealed record Box(string Name, AvaloniaProperty Property, object Value, Func<Visual, bool> IsDrawnBy);

    private static readonly Box[] Boxes =
    [
        new("Background", TemplatedControl.BackgroundProperty, Marker, visual => visual switch
        {
            Border border => ReferenceEquals(border.Background, Marker),
            Panel panel => ReferenceEquals(panel.Background, Marker),
            ContentPresenter presenter => ReferenceEquals(presenter.Background, Marker),
            Shape shape => ReferenceEquals(shape.Fill, Marker),
            _ => false,
        }),
        new("BorderBrush", TemplatedControl.BorderBrushProperty, Marker, visual => visual switch
        {
            Border border => ReferenceEquals(border.BorderBrush, Marker),
            ContentPresenter presenter => ReferenceEquals(presenter.BorderBrush, Marker),
            Shape shape => ReferenceEquals(shape.Stroke, Marker),
            _ => false,
        }),
        new("BorderThickness", TemplatedControl.BorderThicknessProperty, new Thickness(5), visual => visual switch
        {
            Border border => border.BorderThickness == new Thickness(5),
            ContentPresenter presenter => presenter.BorderThickness == new Thickness(5),
            Shape shape => shape.StrokeThickness == 5,
            _ => false,
        }),
        new("CornerRadius", TemplatedControl.CornerRadiusProperty, new CornerRadius(19), visual => visual switch
        {
            Border border => border.CornerRadius == new CornerRadius(19),
            ContentPresenter presenter => presenter.CornerRadius == new CornerRadius(19),
            _ => false,
        }),
        new("Padding", TemplatedControl.PaddingProperty, new Thickness(31), visual => visual switch
        {
            Border { Padding: var padding } when padding == new Thickness(31) => true,
            ContentPresenter { Padding: var padding } when padding == new Thickness(31) => true,
            Control control => control.Margin == new Thickness(31),
            _ => false,
        }),
    ];

    /// <summary>Controls that cannot honor a property, each with the reason.</summary>
    private static readonly Dictionary<(Type Control, string Property), string> Exceptions = new()
    {
        [(typeof(DateTimeField), "Padding")] = "The box is the framework's date picker, which lays out fixed columns and has no padding.",
        [(typeof(TimeField), "Padding")] = "The box is the framework's time picker, which lays out fixed columns and has no padding.",
        [(typeof(Divider), "Padding")] = "A divider is a line, with nothing inside it to pad.",
    };

    /// <summary>Whole controls outside the contract, each with the reason.</summary>
    private static readonly Dictionary<Type, string> Skipped = new()
    {
        [typeof(DataGridRowControl)] = "Built by the grid to host a row; DataGridRow is the one to style.",
        [typeof(DataGridViewportPresenter)] = "Built by the grid to keep a wide row's content in view; it has no look of its own.",
        [typeof(DataGridRowDetailsPresenter)] = "Built by the grid around the row details template, which supplies the look.",
    };

    /// <summary>Controls that start in a variant, whose style outranks a plain type selector. A class selector or a local value works.</summary>
    private static readonly HashSet<(Type Control, string Property)> StartsInVariant =
    [
        (typeof(FloatingActionButton), "CornerRadius"), // Shape starts as Pill
        (typeof(FloatingActionButton), "Padding"), // starts round, with no room to pad
    ];

    public static TheoryData<Type> Controls()
    {
        var data = new TheoryData<Type>();
        foreach (var type in typeof(MillworkButton).Assembly.GetExportedTypes()
                     .Where(type => typeof(TemplatedControl).IsAssignableFrom(type) && !type.IsAbstract
                                    && !type.ContainsGenericParameters && type.GetConstructor(Type.EmptyTypes) is not null
                                    && type != typeof(Sparkline) && !Skipped.ContainsKey(type))
                     .OrderBy(type => type.Name, StringComparer.Ordinal))
            data.Add(type);
        return data;
    }

    [AvaloniaTheory]
    [MemberData(nameof(Controls))]
    public void Box_properties_reach_the_surface(Type type)
    {
        var ignored = new List<string>();
        var boxes = Boxes.Where(box => !Exceptions.ContainsKey((type, box.Name))).ToArray();

        var before = Create(type);
        SetAll(before);
        Show(before, "set before loading", boxes);

        Show(Create(type), "set after loading", boxes, afterLoad: SetAll);

        // A plain type selector is the weakest way an application can set a value.
        var style = new Style(x => x.OfType(type));
        foreach (var box in boxes) style.Setters.Add(new Setter(box.Property, box.Value));
        Show(Create(type), "set by an application style", boxes.Where(box => !StartsInVariant.Contains((type, box.Name))), style);

        foreach (var (variant, value) in Variants(type))
        {
            var control = Create(type);
            SetAll(control);
            // Changing the variant after loading is the harder case: the variant's defaults arrive last.
            Show(control, $"{variant.Name}={value}", boxes, afterLoad: loaded => loaded.SetValue(variant, value));
        }

        Assert.True(ignored.Count == 0, string.Join(Environment.NewLine, ignored));

        void SetAll(Control control)
        {
            foreach (var box in boxes) control.SetValue(box.Property, box.Value);
        }

        void Show(Control control, string how, IEnumerable<Box> expected, Style? style = null, Action<Control>? afterLoad = null)
        {
            var window = new Window { Width = 1000, Height = 600, Content = control };
            if (style is not null) window.Styles.Add(style);
            window.Show();
            Settle(window);
            if (afterLoad is not null)
            {
                // Some surfaces fade to a new color; look at where they end up, not at a frame along the way.
                foreach (var part in control.GetVisualDescendants().OfType<Control>()) part.Transitions = null;
                afterLoad(control);
                Settle(window);
            }

            var parts = control.GetVisualDescendants().ToArray();
            Assert.True(parts.Length > 0, $"{type.Name} has no parts, so the check proves nothing.");
            ignored.AddRange(expected.Where(box => !parts.Any(box.IsDrawnBy)).Select(box => $"{type.Name}.{box.Name} ({how})"));
            window.Content = null;
            window.Close();
        }
    }

    /// <summary>A state has to stay visible on a control whose colors the application chose.</summary>
    [AvaloniaFact]
    public void States_still_show_over_application_colors()
    {
        AssertPartChanges(new Card { IsSelectable = true, Content = "x" }, "PART_Root", Border.BackgroundProperty, card => card.IsSelected = true);
        AssertPartChanges(new TextField(), "PART_Field", Border.BorderBrushProperty, field => field.ErrorText = "Required");
        AssertPartChanges(new Dropdown(), "PART_Field", Border.BorderBrushProperty, field => field.ErrorText = "Required");
        AssertPartChanges(new Dropdown(), "PART_Field", Border.BackgroundProperty, field => field.IsEnabled = false);
        AssertPartChanges(new ColorField(), "PART_Root", Border.BorderBrushProperty, field => field.ErrorText = "Required");
        AssertPartChanges(new DateTimeField(), "PART_Picker", TemplatedControl.BorderBrushProperty, field => field.ErrorText = "Required");
        AssertPartChanges(new MillworkButton { Content = "x" }, "PART_Root", Border.BackgroundProperty, button => button.IsEnabled = false);
        AssertPartChanges(new SegmentedControlItem { Content = "x" }, "PART_Root", Border.BackgroundProperty, item => item.IsSelected = true);

        static void AssertPartChanges<T>(T control, string part, AvaloniaProperty property, Action<T> enterState) where T : TemplatedControl
        {
            control.Background = Marker;
            control.BorderBrush = Marker;
            var window = new Window { Width = 600, Height = 400, Content = control };
            window.Show();
            Settle(window);
            var target = control.GetVisualDescendants().OfType<Control>().First(visual => visual.Name == part);
            Assert.Same(Marker, target.GetValue(property));
            target.Transitions = null;
            enterState(control);
            Settle(window);
            Assert.False(ReferenceEquals(Marker, target.GetValue(property)), $"{typeof(T).Name}: the state is hidden by the application's {property.Name}.");
            window.Close();
        }
    }

    /// <summary>A sparkline draws itself and has no parts to look at, so compare what it paints.</summary>
    [AvaloniaFact]
    public void Box_properties_change_what_a_sparkline_draws()
    {
        var sparkline = new Sparkline
        {
            Values = [1, 4, 2, 5], Width = 160, Height = 80,
            Background = Brushes.White, BorderBrush = Brushes.Black, BorderThickness = new Thickness(1),
        };
        var window = new Window { Width = 200, Height = 120, Content = sparkline };
        window.Show();
        foreach (var box in Boxes)
        {
            var before = Frame(window);
            sparkline.SetValue(box.Property, box.Value);
            Assert.False(before.AsSpan().SequenceEqual(Frame(window)), $"Sparkline ignores {box.Name}.");
        }
        window.Close();
    }

    /// <summary>One definition per shared property: the same name cannot come to mean two things.</summary>
    [AvaloniaFact]
    public void Fields_and_overlays_share_their_common_properties()
    {
        var types = typeof(MillworkButton).Assembly.GetExportedTypes().Where(type => typeof(AvaloniaObject).IsAssignableFrom(type) && !type.ContainsGenericParameters);
        foreach (var type in types)
        {
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(type.TypeHandle);
            foreach (var property in AvaloniaPropertyRegistry.Instance.GetRegistered(type))
            {
                AvaloniaProperty? shared = property.Name switch
                {
                    "HelperText" => FieldProperties.HelperTextProperty,
                    // The grid's edit context is not a field: its message belongs to the row being edited.
                    "ErrorText" when type != typeof(DataGridEditContext) => FieldProperties.ErrorTextProperty,
                    "TrapFocus" => ModalFocusProperties.TrapFocusProperty,
                    "RestoreFocus" => ModalFocusProperties.RestoreFocusProperty,
                    "InitialFocusControl" => ModalFocusProperties.InitialFocusControlProperty,
                    "FinalFocusControl" => ModalFocusProperties.FinalFocusControlProperty,
                    _ => null,
                };
                if (shared is not null) Assert.True(ReferenceEquals(shared, property), $"{type.Name}.{property.Name} has a definition of its own.");
            }
        }

        Assert.Same(TextField.ErrorTextProperty, Dropdown.ErrorTextProperty);
        Assert.Same(Dialog.TrapFocusProperty, Sheet.TrapFocusProperty);
        Assert.True(new Dialog().TrapFocus);
    }

    [Fact]
    public void Every_exception_names_a_live_control_and_a_reason()
    {
        Assert.All(Exceptions, entry => Assert.False(string.IsNullOrWhiteSpace(entry.Value)));
        Assert.All(Skipped, entry => Assert.False(string.IsNullOrWhiteSpace(entry.Value)));
        Assert.All(Exceptions.Keys, key => Assert.Contains(Boxes, box => box.Name == key.Property));
    }

    /// <summary>Each value of each enum property Millwork itself declares: variants, sizes, tones, placements.</summary>
    private static IEnumerable<(AvaloniaProperty Property, object Value)> Variants(Type type) =>
        from property in AvaloniaPropertyRegistry.Instance.GetRegistered(type)
        where property.PropertyType.IsEnum && !property.IsReadOnly && property.OwnerType.Assembly == typeof(MillworkButton).Assembly
        from object value in Enum.GetValues(property.PropertyType)
        select (property, value);

    private static Control Create(Type type)
    {
        var control = (Control)Activator.CreateInstance(type)!;
        // Messages and overlays draw only while they have something to show.
        control.IsVisible = true;
        type.GetProperty("IsOpen", BindingFlags.Public | BindingFlags.Instance)?.SetValue(control, true);
        return control;
    }

    private static byte[] Frame(Window window)
    {
        Settle(window);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        using var stream = new MemoryStream();
        using (var captured = window.CaptureRenderedFrame()!) captured.Save(stream);
        return stream.ToArray();
    }

    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
