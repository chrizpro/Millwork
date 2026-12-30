using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using MyApp;
using Xunit;

namespace AvaloniaControls.Kit.Tests.Documentation;

/// <summary>Runs the classes that the "Build on the Kit" pages show, which the pages include from the Examples folder.</summary>
public class ExampleTests
{
    internal static ResourceInclude PriorityTheme() => new(new Uri("avares://AvaloniaControls.Kit.Tests"))
        { Source = new Uri("avares://AvaloniaControls.Kit.Tests/Documentation/Examples/PriorityField.axaml") };

    private static Window Show(Control control)
    {
        var window = new Window { Width = 400, Height = 300, Content = control };
        window.Show();
        Settle(window);
        return window;
    }

    private static void Settle(Window window) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); }

    [AvaloniaFact]
    public void A_customer_picker_refuses_archived_customers_and_keeps_the_dropdown_theme()
    {
        var ada = new Customer("Ada"); var old = new Customer("Old", IsArchived: true);
        var picker = new CustomerPicker { ItemsSource = new[] { ada, old } };
        var window = Show(picker);
        Assert.NotNull(picker.Template);

        picker.SelectedItem = ada;
        picker.SelectedItem = old;
        Assert.Same(ada, picker.SelectedItem);

        picker.AllowsArchived = true;
        picker.SelectedItem = old;
        Assert.Same(old, picker.SelectedItem);
        window.Close();
    }

    /// <summary>What "Derive from a control" says about styles and themes.</summary>
    [AvaloniaFact]
    public void Styles_find_a_derived_control_by_the_style_key()
    {
        var styles = (Avalonia.Styling.Styles)Avalonia.Markup.Xaml.AvaloniaRuntimeXamlLoader.Load("""
            <Styles xmlns="https://github.com/avaloniaui" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:kit="https://schemas.avaloniacontrols.dev/kit" xmlns:local="using:MyApp">
              <Styles.Resources>
                <ControlTheme x:Key="{x:Type local:CompactCustomerPicker}" TargetType="local:CompactCustomerPicker"
                              BasedOn="{StaticResource {x:Type kit:Dropdown}}">
                  <Setter Property="Size" Value="Small" />
                </ControlTheme>
              </Styles.Resources>
              <Style Selector="kit|Dropdown"><Setter Property="Label" Value="dropdown" /></Style>
              <Style Selector="local|CustomerPicker"><Setter Property="Tag" Value="picker" /></Style>
              <Style Selector=":is(local|CustomerPicker)"><Setter Property="HelperText" Value="is picker" /></Style>
            </Styles>
            """, typeof(ExampleTests).Assembly);
        var picker = new CustomerPicker(); var compact = new CompactCustomerPicker();
        var host = new StackPanel { Children = { picker, compact } };
        host.Styles.Add(styles);
        var window = Show(host);
        Assert.Equal(("dropdown", null, null), (picker.Label, picker.Tag, picker.HelperText));
        Assert.Equal((null, null, "is picker"), (compact.Label, compact.Tag, compact.HelperText));
        Assert.Equal(ControlSize.Small, compact.Size);
        Assert.NotNull(compact.Template);
        window.Close();
    }

    [AvaloniaFact]
    public void A_note_field_says_when_it_is_nearly_full()
    {
        var note = new NoteField { MaxLength = 10, Text = "12345678" };
        Assert.DoesNotContain(":nearly-full", note.Classes);
        note.Text = "123456789";
        Assert.Contains(":nearly-full", note.Classes);
    }

    [AvaloniaTheory, InlineData(typeof(LollipopChart)), InlineData(typeof(WaffleChart))]
    public void A_chart_of_your_own_draws_and_highlights_its_values(Type type)
    {
        var chart = (ChartBase)Activator.CreateInstance(type)!;
        chart.Values = [40, 25, 35]; chart.CategoryLabels = ["Rent", "Food", "Fun"];
        var window = Show(chart);
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Assert.NotNull(window.CaptureRenderedFrame());

        chart.Focus();
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Settle(window);
        Assert.Equal("Rent", chart.HighlightedItem?.Label);

        // Pointing at a value finds the same item.
        var position = chart.HighlightedItem!.Position;
        Assert.True(chart.TryHitTest(position, out var item));
        Assert.Equal(40, item!.Value);
        window.Close();
    }

    [AvaloniaFact]
    public async Task A_field_of_your_own_binds_validates_and_can_be_read_only()
    {
        var field = new PriorityField { Label = "Priority", HelperText = "How soon it is needed" };
        Validation.Validation.SetRules(field, [new RequiredRule { Message = "Choose a priority." }]);
        var host = new StackPanel { Children = { field } };
        host.Resources.MergedDictionaries.Add(PriorityTheme());
        var window = Show(host);

        var choices = field.GetVisualDescendants().OfType<SegmentedControl>().Single();
        Assert.Equal(3, choices.ItemCount);
        Assert.False(await Validation.Validation.ValidateAsync(field));
        Assert.Equal("Choose a priority.", field.ErrorText);
        Assert.Equal("Choose a priority.", field.SupportingText);

        choices.SelectedIndex = 2;
        Assert.Equal(Priority.High, field.Value);
        field.Value = Priority.Low;
        Settle(window);
        Assert.Equal(0, choices.SelectedIndex);
        Assert.True(await Validation.Validation.ValidateAsync(field));
        Assert.Equal("How soon it is needed", field.SupportingText);
        window.Close();
    }

    [AvaloniaFact]
    public async Task The_models_work_without_their_controls()
    {
        using var inbox = new InboxViewModel((query, _) => Task.FromResult(new DataGridPage(
            [.. Enumerable.Range(query.PageIndex * query.PageSize, query.PageSize).Select(id => (object)new Message(id, "Hello"))], 40)));
        await inbox.OpenAsync();
        Assert.Equal(20, inbox.Messages.Items.Count);
        await inbox.ShowOlderAsync();
        Assert.Equal(40, inbox.Messages.Items.Count);
        await inbox.ShowOlderAsync();
        Assert.Equal(40, inbox.Messages.Items.Count);

        using var outline = ModelExamples.Outline();
        Assert.Equal(["Guide", "Theming"], outline.Rows.Select(row => row.Node.Label));

        var saved = "";
        using var session = ModelExamples.Edit(new Profile { Name = "Ada" }, (draft, _) => { saved = draft.Name; return Task.FromResult<string?>(null); });
        session.Draft.Name = ""; session.MarkChanged();
        Assert.True(session.IsDirty);
        Assert.False(await session.SaveAsync());
        Assert.Equal("Enter a name.", session.Error);
        session.Draft.Name = "Grace"; session.MarkChanged();
        Assert.True(await session.SaveAsync());
        Assert.Equal(("Grace", "Grace"), (saved, session.Value.Name));

        Assert.Equal(["B"], ModelExamples.Affordable([new("A", 50), new("B", 300), new("C", 900)]).Select(project => project.Name));
    }

    [AvaloniaFact]
    public void A_slider_uses_a_scale_of_your_own()
    {
        var scale = new SquareRootScale();
        Assert.Equal(.5, scale.ToPosition(25, 0, 100), 6);
        Assert.Equal(25, scale.FromPosition(.5, 0, 100), 6);
        var window = Show(new AvaloniaControls.Kit.Controls.Slider { Minimum = 0, Maximum = 100, Value = 25, Mapping = scale, Width = 300 });
        Assert.NotNull(window.CaptureRenderedFrame());
        window.Close();
    }
}
