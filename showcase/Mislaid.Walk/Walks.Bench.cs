using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Controls;
using Mislaid.Data;
using Carousel = Millwork.Controls.Carousel;
using Slider = Millwork.Controls.Slider;
using Mislaid.ViewModels;

namespace Mislaid.Walk;

public static partial class Walks
{
    private static readonly string[] Ways = ["Way1", "Way2", "Way3", "Way4", "Way5"];
    private static Chip Way(Visitor v, string name) => v.All<Chip>().Single(chip => chip.Name == name);
    private static void Segment(Visitor v, string group, string words) => v.Click(v.Get<SegmentedControl>(group).GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == words));

    /// <summary>The corner of a chip has to be painted: that is what makes it a rectangle and not a pill.</summary>
    private static bool HasCorner(Visitor v, Chip chip)
    {
        var root = chip.GetVisualDescendants().OfType<Border>().FirstOrDefault(b => b.Name == "PART_Root");
        return root is not null && root.CornerRadius == default && root.Bounds.Size == chip.Bounds.Size;
    }

    [Walk("bench")]
    private static void Rectangular_chips_in_every_size_and_variant(Visitor v)
    {
        double[] heights = [0, 0, 0];
        foreach (var (size, s) in new[] { "Small", "Medium", "Large" }.Select((x, i) => (x, i)))
        {
            Segment(v, "Sizes", size);
            foreach (var variant in new[] { "Outlined", "Filled", "Tonal", "Solid" })
            {
                Segment(v, "Variants", variant);
                foreach (var name in Ways.Where(n => n != "Way4"))
                {
                    var chip = Way(v, name);
                    Expect(HasCorner(v, chip), $"{name} to have square corners as {size} {variant}, it has {chip.CornerRadius}");
                    Same($"{chip.Size} {chip.Variant}", $"{size} {variant}", name); heights[s] = chip.Bounds.Height;
                }
                Expect(Ways.Select(n => Way(v, n).Bounds.Height).Distinct().Count() == 1, $"all five to be as high as each other in {size}, they are {string.Join(", ", Ways.Select(n => Way(v, n).Bounds.Height))}");
            }
        }
        Expect(heights[0] < heights[1] && heights[1] < heights[2], $"three heights, they are {string.Join(", ", heights)}");
    }

    [Walk("bench")]
    private static void Rectangular_chips_are_pressed_chosen_removed_and_switched_off(Visitor v)
    {
        var model = v.Page<BenchViewModel>(); model.IsSelectable = true; model.IsRemovable = true; v.Wait(60);
        foreach (var name in Ways)
        {
            var chip = Way(v, name); var was = (chip.IsChecked == true);
            v.Click(chip.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == model.Words));
            Same(!was, (chip.IsChecked == true), $"{name} chosen"); Noted("Chip", $"way {name[^1]}");
            v.Click(chip.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_RemoveButton")); Noted("Chip", $"Asked to go: {name}");
            Same(!was, (chip.IsChecked == true), $"{name} chosen after its cross was pressed");
        }
        v.Click("Can be chosen"); var second = Way(v, "Way2"); var before = (second.IsChecked == true); v.Click(second.GetVisualDescendants().OfType<TextBlock>().First()); Same(before, (second.IsChecked == true), "a chip that cannot be chosen");
        v.Click("Available"); DayBook.Entries.Clear(); foreach (var name in Ways) { Expect(!Way(v, name).IsEffectivelyEnabled, $"{name} to be off"); v.Click(Way(v, name)); }
        Expect(DayBook.Entries.All(e => e.Who != "Chip"), "nothing to happen when a chip is off");
    }

    [Walk("bench")]
    private static void Rectangular_chips_work_with_the_keyboard(Visitor v)
    {
        v.Page<BenchViewModel>().IsSelectable = true; v.Page<BenchViewModel>().IsRemovable = true; v.Wait(40);
        foreach (var name in Ways)
        {
            var chip = Way(v, name); chip.Focus(Avalonia.Input.NavigationMethod.Tab); v.Wait(20); var was = (chip.IsChecked == true); DayBook.Entries.Clear();
            v.Key("Space"); Same(!was, (chip.IsChecked == true), $"{name} after Space"); v.Key("Delete"); Noted("Chip", $"Asked to go: {name}");
        }
    }

    [Walk("bench")]
    private static void The_chip_with_a_shape_of_its_own(Visitor v)
    {
        var chip = (ShapedChip)Way(v, "Way5"); var radii = new List<CornerRadius>();
        foreach (var shape in new[] { "Pill", "Rounded", "Rectangle" }) { Segment(v, "Shapes", shape); radii.Add(chip.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Root").CornerRadius); }
        Expect(radii[0].TopLeft > 100 && radii[1].TopLeft is > 0 and < 20 && radii[2] == default, $"three kinds of corners, they are {string.Join(" / ", radii)}");
        Segment(v, "Shapes", "Tag"); Expect(chip.GetVisualDescendants().OfType<TagPlate>().Any(), "a luggage label");
        Expect(chip.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == v.Page<BenchViewModel>().Words), "the words to stay when the template is another one");
        Segment(v, "Shapes", "Pill"); Expect(!chip.GetVisualDescendants().OfType<TagPlate>().Any(), "the usual template back");
    }

    [Walk("bench")]
    private static void The_words_reach_every_chip_and_long_ones_do_not_spill(Visitor v)
    {
        var words = v.Get<TextField>("Words"); v.Click(words); v.Key("Ctrl+A"); v.Type("Belongs to somebody with a very long name");
        foreach (var name in Ways) { var chip = Way(v, name); var text = chip.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text?.StartsWith("Belongs") == true); Expect(text.TranslatePoint(new(text.Bounds.Width, 0), chip)!.Value.X <= chip.Bounds.Width, $"{name} to hold its words"); }
    }

    [Walk("bench")]
    private static void Stickers_are_peeled_off_and_restocked(Visitor v)
    {
        var count = v.Page<BenchViewModel>().Spares.Count; var toy = v.All<ShapedChip>().Single(c => Equals(c.Content, "Not a toy"));
        Expect(toy.GetVisualDescendants().OfType<Picto>().Any(p => p.Kind == "scissors"), "scissors in place of a cross");
        v.Click(toy.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_RemoveButton")); Same(count - 1, v.Page<BenchViewModel>().Spares.Count, "stickers"); Noted("Chip", "peeled off");
        v.Click("New sheet of stickers"); Same(count, v.Page<BenchViewModel>().Spares.Count, "stickers on a new sheet");
    }

    [Walk("bench")]
    private static void A_tag_is_turned_cut_and_punched(Visitor v)
    {
        var dial = v.Get<Dial>("Tilt"); dial.Focus(Avalonia.Input.NavigationMethod.Tab); v.Key("Up"); Same(5d, dial.Value, "the dial after one step up"); v.Key("Home"); Same(-30d, dial.Value, "the dial at Home"); Noted("Dial", "by Keyboard");
        var knob = v.Get<Knob>("Cutter"); knob.Focus(Avalonia.Input.NavigationMethod.Tab); v.Key("End"); Same(80d, knob.Value, "the knob at End"); Same(80d, v.Get<TagPlate>("Plate").Cut, "the corners of the tag");
        var hole = v.Get<Slider>("Hole"); hole.Focus(Avalonia.Input.NavigationMethod.Tab); v.Key("Right"); Same(14d, hole.Value, "the next size of hole"); v.Key("Left"); v.Key("Left"); Same(5d, hole.Value, "two sizes down");
        var line = v.Get<Slider>("Line"); line.Focus(Avalonia.Input.NavigationMethod.Tab); var was = line.Value; v.Key("Right"); Same(was + .5, line.Value, "half a pixel more line");
        var copies = v.Get<Slider>("Copies"); copies.Focus(Avalonia.Input.NavigationMethod.Tab); v.Key("End"); Same(10000d, copies.Value, "the most copies"); v.Key("Home"); Same(1d, copies.Value, "the fewest copies"); Noted("Slider", "1 copies");
        Same(dial.Fraction, v.Get<DialGauge>("Gauge").Fraction, "the gauge that follows the dial");
    }

    [Walk("bench")]
    private static void Colors_are_chosen_five_ways(Visitor v)
    {
        var model = v.Page<BenchViewModel>(); var first = model.Card;
        var spectrum = v.Get<ColorSpectrum>("Spectrum"); v.Drag(spectrum, 40, 20); Expect(model.Card != first, "the card to change when the square is dragged"); var second = model.Card;
        var hue = v.Get<ColorTrack>("Hue"); hue.Focus(Avalonia.Input.NavigationMethod.Tab); for (var i = 0; i < 8; i++) v.Key("Right"); Expect(model.Card != second, "the card to change with the hue");
        v.Key("Tab"); v.Key("Right"); v.Key("Enter"); Expect(Benchwork.Cards.Contains(model.Card), $"a card from the palette, it is {model.Card}");
        var ink = v.Get<ColorPicker>("InkPicker"); var hex = ink.GetVisualDescendants().OfType<TextBox>().First(t => t.IsEffectivelyVisible); var old = model.Ink;
        v.Click(hex); v.Key("Ctrl+A"); v.Type("#FFE000"); v.Key("Enter"); Same(old, model.Ink, "ink that is too pale to print");
        v.Click(hex); v.Key("Ctrl+A"); v.Type("#7A1F3D"); v.Key("Enter"); Same(Color.Parse("#7A1F3D"), model.Ink, "ink typed as a number"); Noted("Color picker", "7A1F3D");
        var ribbon = v.Get<ColorField>("Ribbon"); var was = ribbon.Color; v.Click(ribbon); v.Wait(200);
        Expect(ribbon.IsOpen, "the ribbon’s picker to open"); v.Drag(v.All<ColorSpectrum>().Last(), -40, 30); Noted("Color field, trying", "#"); Same(was, ribbon.Color, "the ribbon before it is confirmed");
        v.Key("Escape"); v.Wait(200); Same(was, ribbon.Color, "the ribbon after Escape"); Noted("Color field", "as it was");
    }

    [Walk("bench")]
    private static void The_press_runs(Visitor v)
    {
        v.Click(v.Get<Millwork.Controls.Button>("Press")); v.Wait(80); Expect(v.Says("Pressing"), "the button to say it is pressing");
        var again = DayBook.Entries.Count; v.Click(v.Get<Millwork.Controls.Button>("Press"));
        Expect(v.Until(() => DayBook.Has("Button", "tags pressed"), 9000), "the run to end"); Noted("Progress", "done"); Same(1, DayBook.Entries.Count(e => e.Who == "Button"), "runs"); Expect(v.Says("100"), "a hundred in the ring");
    }

    [Walk("bench")]
    private static void The_trail_the_comparison_and_the_drawers(Visitor v)
    {
        var compare = v.Get<Compare>("Winter"); v.Drag(compare, 120, 0); Noted("Compare", "%"); var at = compare.Position; compare.GetVisualDescendants().OfType<Control>().Prepend(compare).First(c => c.Focusable).Focus(Avalonia.Input.NavigationMethod.Tab); v.Key("Left"); Expect(Math.Abs(at - .1 - compare.Position) < .001, $"a tenth less, {at} became {compare.Position}");
        Expect(!v.Says("Guillotine") && v.All<BreadcrumbItem>().Any(), "the middle of the trail folded"); v.Click(v.Get<Breadcrumb>("Trail").GetVisualDescendants().OfType<TextBlock>().First(t => t.Text is "…" or "..." && t.IsEffectivelyVisible)); v.Wait(60); Expect(v.Says("Guillotine"), "the whole trail"); v.Click("Mill"); Noted("Breadcrumb", "Mill");
        var string_ = v.Get<Accordion>("String"); v.Click("Fishing line"); v.Wait(300); Same(1, string_.ExpandedIndex, "the open drawer"); Noted("Accordion", "fishing");
        v.Click("Fishing line"); v.Wait(200); Same(1, string_.ExpandedIndex, "the open drawer, which cannot be the last to close"); v.Click("Wire"); v.Wait(100); Same(1, string_.ExpandedIndex, "a drawer that is locked");
        var drawers = v.Get<Tabs>("Drawers"); v.Click("Locked"); Expect(drawers.SelectedIndex != 2, "the locked tab to stay shut"); v.Click("Clerks"); Same(1, drawers.SelectedIndex, "the tab"); Expect(v.Says("and 11"), "how many are not shown"); Expect(v.Says("4.2k") && v.Says("999+"), "two ways to round");
        v.Click("Hints"); v.Hover(v.Get<Millwork.Controls.Button>("Quick")); v.Wait(150); Expect(v.Says("There already"), "the quick hint");
        v.Hover(v.Get<Millwork.Controls.Button>("Rich")); Expect(v.Until(() => v.Says("Tied by hand"), 2500), "a hint with a picture");
    }

    [Walk("bench", 390, 844)]
    private static void The_bench_fits_a_phone(Visitor v) => Fits(v);

    /// <summary>Nothing sticks out of the side of the page.</summary>
    private static void Fits(Visitor v)
    {
        var page = v.All<ScrollViewer>().First(s => s.Classes.Contains("page")); Expect(page.Extent.Width <= page.Viewport.Width + .5, $"the page to fit, it is {page.Extent.Width} in {page.Viewport.Width}");
        foreach (var control in page.GetVisualDescendants().OfType<Control>().Where(c => c.IsEffectivelyVisible && c.Bounds.Width > 0 && c is TextBlock or Millwork.Controls.Button or Chip or TextField or Slider))
        {
            if (control.GetVisualAncestors().TakeWhile(a => a != page).Any(a => a is ScrollViewer or Carousel or SwipeActionRow or HeatMap or TextBox)) continue;
            var right = control.TranslatePoint(new(control.Bounds.Width, 0), page)!.Value.X; if (right > page.Bounds.Width + 1) Expect(false, $"{control.GetType().Name} {control.Name} “{(control as TextBlock)?.Text ?? (control as ContentControl)?.Content}” to stay on the page, it ends at {right:0} of {page.Bounds.Width:0}");
        }
    }
}
