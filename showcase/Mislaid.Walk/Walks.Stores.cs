using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;
using Carousel = Millwork.Controls.Carousel;
using Calendar = Millwork.Controls.Calendar;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;
using MenuItem = Millwork.Controls.MenuItem;

namespace Mislaid.Walk;

public static partial class Walks
{
    private static TreeNode Node(Visitor v, string words) => v.All<TreeNode>().First(n => Equals(n.Header, words));

    [Walk("stores")]
    private static void The_basement_is_opened_ticked_and_renamed(Visitor v)
    {
        var bag = Node(v, "Bag"); bag.Focus(NavigationMethod.Tab); v.Key("Right"); Expect(v.Until(() => bag.Items.OfType<TreeNode>().Any()), "bays once somebody has looked"); v.Wait(150); Noted("Tree", "bays in Bag");
        v.Click(bag.GetVisualDescendants().OfType<Avalonia.Controls.CheckBox>().First()); v.Wait(60); Expect(v.Get<TextBlock>("Swept").Text!.EndsWith("ticked") && v.Get<TextBlock>("Swept").Text != "Nothing ticked", $"what is ticked, it says “{v.Get<TextBlock>("Swept").Text}”"); var bay = bag.Items.OfType<TreeNode>().First(); Same(true, bay.IsChecked, "a bay in a ticked aisle");
        v.Click(bay.GetVisualDescendants().OfType<Avalonia.Controls.CheckBox>().First()); v.Wait(60); Expect(bag.IsChecked is null, "an aisle that is partly ticked");
        bay.Focus(NavigationMethod.Tab); v.Key("F2"); v.Wait(60); var name = bay.GetVisualDescendants().OfType<TextBox>().First(t => t.IsEffectivelyVisible); v.Key("Ctrl+A"); v.Type("A name that is far too long for a sign"); v.Key("Enter"); v.Wait(150); Expect(v.Says("will not fit on the sign"), "why the name is refused"); v.Key("Ctrl+A"); v.Type("Secret bay"); v.Key("Enter"); v.Wait(250); Expect(v.Says("fire officer"), "the fire officer");
        v.Key("Ctrl+A"); v.Type("Heavy things"); v.Key("Enter"); v.Wait(250); Same("Heavy things", bay.Header, "the bay"); Noted("Tree", "Heavy things"); bay.Focus(NavigationMethod.Tab); v.Key("F2"); v.Type("x"); v.Key("Escape"); v.Wait(60); Same("Heavy things", bay.Header, "the bay after Escape");
        var cupboard = Node(v, "The locked cupboard"); cupboard.Focus(NavigationMethod.Tab); v.Key("Right"); Expect(v.Until(() => v.Says("Nobody has the key")), "why the cupboard stays shut"); v.Click("Close all"); v.Wait(100); Expect(!bag.IsExpanded, "every aisle shut"); v.Click("Open all"); v.Wait(700); Expect(v.All<TreeNode>().Count() > 40, "every aisle open");
    }

    [Walk("stores")]
    private static void The_wall_between_is_moved(Visitor v)
    {
        var split = v.Get<Splitter>("Split"); var handle = Inside<Border>(split, b => b.Name == "PART_Handle"); var was = split.ActualFirstSize; v.Drag(handle, 100, 0); Expect(Math.Abs(split.ActualFirstSize - was - 100) < 2, $"a hundred more, {was} became {split.ActualFirstSize}"); Noted("Splitter", "wide");
        v.Drag(handle, -600, 0); Expect(split.ActualFirstSize >= 220 || split.IsFirstCollapsed, $"not smaller than it may be, it is {split.ActualFirstSize}"); split.Focus(NavigationMethod.Tab); was = split.ActualFirstSize; v.Key("Right"); Same(was + 24, split.ActualFirstSize, "a step with the arrow key"); Same(3, v.Model.Page + 1, "the page, which a drag does not turn");
    }

    [Walk("stores")]
    private static void Oddities_are_searched_paged_and_added(Visitor v)
    {
        var view = v.Get<DataView>("Oddities"); v.Until(() => v.Says("Snow globe")); v.Click(Inside<Button>(view, b => b.Content is "›" or "Next" || b.Name?.Contains("Next") == true)); v.Wait(400); Expect(v.Page<StoresViewModel>().Cards.PageIndex == 1, "the second page");
        v.Click(v.Get<CheckBox>("Tiles")); v.Wait(100); Same(DataViewLayout.List, view.Layout, "the layout"); v.Click(v.Get<CheckBox>("Tiles")); v.Click(v.Get<CheckBox>("Feed")); v.Wait(500); var before = v.Page<StoresViewModel>().Cards.Items.Count;
        var scroll = view.GetVisualDescendants().OfType<ScrollViewer>().First(s => s.Extent.Height > s.Viewport.Height + 10 && s.IsEffectivelyVisible); scroll.Offset = new(0, scroll.Extent.Height); v.Wait(600); Expect(v.Page<StoresViewModel>().Cards.Items.Count > before, $"more at the end of the list, {before} became {v.Page<StoresViewModel>().Cards.Items.Count}");
        v.Click(Inside<TextBox>(view)); v.Type("tuba"); v.Wait(700); Expect(v.Page<StoresViewModel>().Cards.Items.Cast<LostItem>().All(i => i.What.Contains("Tuba")), "only tubas");
    }

    [Walk("stores")]
    private static void A_label_is_corrected(Visitor v)
    {
        var model = v.Page<StoresViewModel>(); v.Click(v.Get<ItemsControl>("ShelfRow").GetVisualDescendants().OfType<Card>().First()); v.Wait(150); Expect(model.Held is not null, "something in our hands"); var item = model.Held!; var was = item.What; var editor = v.Get<RecordEditor>("Editor");
        Fill(v, Inside<TextField>(editor, f => f.Label == "What it is"), "Something else"); Same(was, item.What, "the thing itself while it is being corrected"); Fill(v, Inside<TextField>(editor, f => f.Label == "Shelf"), "B"); v.Key("Tab"); v.Click(Inside<Button>(editor, b => b.Content is "Save")); v.Wait(150); Expect(v.Says("a letter and a number"), "what is wrong with the shelf");
        Fill(v, Inside<TextField>(editor, f => f.Label == "Shelf"), "C3"); v.Click("Jam the label printer"); v.Click(Inside<Button>(editor, b => b.Content is "Save")); v.Wait(500); Expect(v.Says("printer has jammed"), "the jam"); v.Click("Jam the label printer"); v.Click(Inside<Button>(editor, b => b.Content is "Save")); v.Wait(500); Same("Something else", item.What, "the thing after saving"); Noted("Record editor", "Something else"); item.What = was;
        var shelf = v.Get<DataPaginator>("Shelf"); v.Click(shelf.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Last(b => b.IsEffectivelyVisible)); v.Wait(60); Same(7, model.ShelfPage, "the last page"); Expect(v.Says("43–48 of 48"), "which ones these are"); v.Click(Inside<ComboBox>(shelf)); v.Wait(100); v.Click("24"); v.Wait(100); Same(24, model.ShelfSize, "how many at a time"); Expect(model.ShelfRow.Count > 0, $"something on the shelf on page {model.ShelfPage}");
    }

    [Walk("stores")]
    private static void The_van_is_loaded(Visitor v)
    {
        var model = v.Page<StoresViewModel>(); var where = v.Get<TreeSelect>("Where"); v.Click(where); v.Wait(150); v.Click("Coast line"); v.Wait(100); Expect(model.Destination is null, "a line that is not a place"); v.Click("Dunmouth"); v.Wait(150); Same("Dunmouth", $"{model.Destination}", "where the van goes"); Noted("Tree select", "Dunmouth");
        var pick = v.Get<PickList>("Loading"); pick.BringIntoView(); v.Wait(100); var (waiting, van) = (model.Waiting.Count, model.Van.Count); var goldfish = pick.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == ((LostItem)model.Waiting[2]).What && t.IsEffectivelyVisible); v.Click(goldfish); v.Click(Inside<Avalonia.Controls.Button>(pick, b => b.Name == "PART_MoveToTarget")); v.Wait(60); Same((waiting - 1, van + 1), (model.Waiting.Count, model.Van.Count), "after one is loaded"); Noted("Pick list", "1 moved");
        var filter = pick.GetVisualDescendants().OfType<TextBox>().First(t => t.IsEffectivelyVisible); v.Click(filter); v.Type("umbrella"); v.Wait(150); v.Click(Inside<Avalonia.Controls.Button>(pick, b => b.Name == "PART_MoveAllToTarget")); v.Wait(60); Expect(model.Waiting.Cast<LostItem>().All(i => !i.What.Contains("umbrella", StringComparison.OrdinalIgnoreCase)) && model.Waiting.Count > 0, "only the umbrellas to move when the list is narrowed to them");
        var last = (LostItem)model.Van[^1]; v.Click(pick.GetVisualDescendants().OfType<TextBlock>().Last(t => t.Text == last.What && t.IsEffectivelyVisible)); v.Click(Inside<Avalonia.Controls.Button>(pick, b => b.Name == "PART_MoveUp")); v.Wait(60); Same(model.Van.Count - 2, model.Van.IndexOf(last), "one place up");
    }

    [Walk("stores", 390, 844)]
    private static void The_stores_fit_a_phone(Visitor v) => Fits(v);
}
