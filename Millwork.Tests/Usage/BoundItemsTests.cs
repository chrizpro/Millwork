using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

public sealed record Place(string Name, string Note);
public sealed record Area(string Title, ObservableCollection<Place> Places);

/// <summary>Lists made of parts of their own, filled from a view model instead of written in XAML.</summary>
public class BoundItemsTests
{
    private const string Ns = "xmlns='https://github.com/avaloniaui' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' xmlns:mw='urn:millwork' xmlns:t='using:Millwork.Tests.Usage'";

    [AvaloniaFact]
    public void A_sectioned_list_makes_a_section_for_each_group()
    {
        var list = AvaloniaRuntimeXamlLoader.Parse<SectionedList>($$$"""
            <mw:SectionedList {{{Ns}}} x:DataType='t:Area'>
              <mw:SectionedList.ItemContainerTheme>
                <ControlTheme TargetType='mw:ListSection' BasedOn='{StaticResource {x:Type mw:ListSection}}' x:DataType='t:Area'>
                  <Setter Property='Header' Value='{Binding Title}' />
                  <Setter Property='ItemsSource' Value='{Binding Places}' />
                  <Setter Property='ItemTemplate'>
                    <DataTemplate x:DataType='t:Place'><mw:ListItem Content='{Binding Name}' SupportingText='{Binding Note}' /></DataTemplate>
                  </Setter>
                </ControlTheme>
              </mw:SectionedList.ItemContainerTheme>
            </mw:SectionedList>
            """);
        var areas = new ObservableCollection<Area> { new("North", [new("Oslo", "Wet"), new("Bergen", "Wetter")]) };
        list.ItemsSource = areas;
        using var person = new Person(list);

        Assert.Equal("North", person.Find<ListSection>().Header);
        Assert.Equal(["Oslo", "Bergen"], person.All<ListItem>().Select(row => row.Content));

        areas.Add(new("South", [new("Porto", "Dry")])); areas[0].Places.RemoveAt(0); Person.Settle();
        Assert.Equal(["North", "South"], person.All<ListSection>().Select(section => section.Header));
        Assert.Equal(["Bergen", "Porto"], person.All<ListItem>().Select(row => row.Content));
    }

    [AvaloniaFact]
    public void Bottom_navigation_makes_a_destination_for_each_item()
    {
        var bar = AvaloniaRuntimeXamlLoader.Parse<BottomNavigation>($$$"""
            <mw:BottomNavigation {{{Ns}}} LabelPolicy='SelectedOnly'>
              <mw:BottomNavigation.ItemContainerTheme>
                <ControlTheme TargetType='mw:BottomNavigationItem' BasedOn='{StaticResource {x:Type mw:BottomNavigationItem}}' x:DataType='t:Place'>
                  <Setter Property='Label' Value='{Binding Name}' />
                  <Setter Property='Badge' Value='{Binding Note}' />
                </ControlTheme>
              </mw:BottomNavigation.ItemContainerTheme>
            </mw:BottomNavigation>
            """);
        bar.ItemsSource = new[] { new Place("Home", ""), new Place("Inbox", "3") };
        var chosen = new Model(0);
        bar.Bind(BottomNavigation.SelectedIndexProperty, new Binding("Value") { Source = chosen, Mode = BindingMode.TwoWay });
        using var person = new Person(bar);

        var items = person.All<BottomNavigationItem>().ToArray();
        Assert.Equal(["Home", "Inbox"], items.Select(item => item.Label));
        Assert.Equal("3", items[1].Badge);
        Assert.All(items, item => Assert.Equal(BottomNavigationLabelPolicy.SelectedOnly, item.LabelPolicy));
        person.Press(items[1]);
        Assert.Equal(1, chosen.Value);
    }

    [AvaloniaFact]
    public void Bottom_navigation_shows_plain_names_without_any_template()
    {
        using var person = new Person(new BottomNavigation { ItemsSource = new[] { "Home", "Inbox" } });
        Assert.Equal(["Home", "Inbox"], person.All<BottomNavigationItem>().Select(item => item.Label));
    }
}

/// <summary>Small parts that belong in the page, next to the control they are for.</summary>
public class PartsInXamlTests
{
    private const string Ns = "xmlns='https://github.com/avaloniaui' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' xmlns:mw='urn:millwork'";

    [AvaloniaFact]
    public void Slider_marks_and_reference_lines_can_be_written_in_XAML()
    {
        var slider = AvaloniaRuntimeXamlLoader.Parse<Millwork.Controls.Slider>($"<mw:Slider {Ns}><mw:Slider.Marks><mw:SliderMark Value='5' Label='Five' /><mw:SliderMark Value='9' /></mw:Slider.Marks></mw:Slider>");
        Assert.Equal([new SliderMark(5, "Five"), new SliderMark(9)], slider.Marks);
        var chart = AvaloniaRuntimeXamlLoader.Parse<LineChart>($"<mw:LineChart {Ns}><mw:LineChart.ReferenceLines><mw:ChartReferenceLine Value='80' Label='Full' Brush='Red' /></mw:LineChart.ReferenceLines></mw:LineChart>");
        Assert.Equal((80d, "Full"), (chart.ReferenceLines[0].Value, chart.ReferenceLines[0].Label));
        Assert.NotNull(chart.ReferenceLines[0].Brush);
        var calendar = AvaloniaRuntimeXamlLoader.Parse<Millwork.Controls.Calendar>($"<mw:Calendar {Ns}><mw:Calendar.Markers><mw:CalendarMarker Date='2026-11-18' Label='Auction' /></mw:Calendar.Markers></mw:Calendar>");
        Assert.Equal("Auction", calendar.Markers[0].Label);
    }
}

/// <summary>What the XAML compiler can see of the library.</summary>
public class ReadOnlyPropertyTests
{
    // Avalonia's compiler takes a private setter for one it may call, and the page then crashes when it opens. A property
    // without a setter is an error in the build instead, with the line it is on.
    [AvaloniaFact]
    public void A_read_only_property_has_no_setter_at_all()
    {
        var hidden = typeof(Millwork.Controls.Button).Assembly.GetExportedTypes()
            .Where(type => typeof(Avalonia.AvaloniaObject).IsAssignableFrom(type))
            .SelectMany(type => type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly))
            .Where(property => property.SetMethod is { IsPublic: false }).Select(property => $"{property.DeclaringType!.Name}.{property.Name}");
        Assert.Empty(hidden);
    }
}
