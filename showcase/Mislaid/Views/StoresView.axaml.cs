using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class StoresView : UserControl
{
    public StoresView()
    {
        InitializeComponent();
        Loading.ItemTextSelector = item => ((LostItem)item).What;
        Shelf.PageSizes.Clear(); foreach (var size in new[] { 6, 12, 24 }) Shelf.PageSizes.Add(size);
        foreach (var kind in Office.Kinds) Basement.Items.Add(Aisle(kind));
        Basement.Items.Add(new TreeNode { Header = "The locked cupboard", Icon = new Picto { Kind = "lock", Size = 16 }, LoadChildrenAsync = async (_, token) => { await Task.Delay(120, token); throw new InvalidOperationException("Nobody has the key."); } });
        SizeChanged += (_, e) =>
        {
            // On a phone the two halves go under each other, with the wall lying between them.
            var narrow = e.NewSize.Width < 700; if (Split.Orientation == (narrow ? Avalonia.Layout.Orientation.Vertical : Avalonia.Layout.Orientation.Horizontal)) return;
            Split.Orientation = narrow ? Avalonia.Layout.Orientation.Vertical : Avalonia.Layout.Orientation.Horizontal;
            Split.Height = narrow ? 1080 : 620; Split.FirstSize = narrow ? 460 : 380; Left.Margin = narrow ? new(0, 0, 0, 14) : new(0, 0, 14, 0); Right.Margin = narrow ? new(0, 14, 0, 0) : new(14, 0, 0, 0);
        };
        DataContextChanged += (_, _) =>
        {
            if (DataContext is not StoresViewModel model) return;
            void Arrange() => Oddities.Layout = model.AsTiles ? DataViewLayout.Tiles : DataViewLayout.List;
            model.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(model.AsTiles)) Arrange(); };
            Arrange(); _ = model.Cards.ReloadAsync();
        };
    }

    /// <summary>An aisle of the basement, whose bays are only known once somebody has gone to look.</summary>
    private TreeNode Aisle(string kind)
    {
        var aisle = new TreeNode { Header = kind, Key = kind, Icon = new Picto { Kind = "folder", Size = 16 }, ShowCheckBox = true, LoadChildrenAsync = LoadBaysAsync };
        aisle.CanReceiveNode = (node, _) => node.Key is string key && key.StartsWith("bay:");
        aisle.CheckChanged += OnTicked;
        aisle.ChildrenLoaded += (_, _) => DayBook.Write("Tree", $"{aisle.Items.Count} bays in {kind}");
        return aisle;
    }

    private async Task<IReadOnlyList<object>> LoadBaysAsync(TreeNode aisle, CancellationToken token)
    {
        await Task.Delay(150, token);
        return [.. Office.Items.Where(i => i.Kind == (string)aisle.Key!).GroupBy(i => i.Shelf).OrderBy(g => g.Key).Select(bay =>
        {
            var node = new TreeNode
            {
                Header = $"Bay {bay.Key}", Key = $"bay:{bay.Key}", ShowCheckBox = true, CanRename = true, Icon = new Picto { Kind = "archive", Size = 16 },
                RenameValidator = name => string.IsNullOrWhiteSpace(name) ? "A bay needs a name." : name.Length > 18 ? "That will not fit on the sign." : null,
                SaveLabelAsync = async (name, stop) => { await Task.Delay(100, stop); return name.Contains("secret", StringComparison.OrdinalIgnoreCase) ? "The fire officer said no." : null; },
            };
            node.LabelChanged += (_, _) => DayBook.Write("Tree", $"Renamed to {node.Header}");
            node.CheckChanged += OnTicked;
            foreach (var item in bay.Take(4)) { var leaf = new TreeNode { Header = item.What, Key = item.Tag, ShowCheckBox = true, CanReceiveNode = (_, _) => false }; leaf.CheckChanged += OnTicked; node.Items.Add(leaf); }
            return (object)node;
        })];
    }

    private void OnTicked(object? sender, EventArgs e)
    {
        static IEnumerable<TreeNode> All(ItemsControl of) => of.Items.OfType<TreeNode>().SelectMany(node => All(node).Prepend(node));
        var ticked = All(Basement).Count(node => node.IsChecked == true && !node.Items.OfType<TreeNode>().Any());
        Swept.Text = ticked == 0 ? "Nothing ticked" : $"{ticked} ticked";
    }

    private void OnOpenAll(object? sender, RoutedEventArgs e) => Basement.ExpandAll();
    private void OnCloseAll(object? sender, RoutedEventArgs e) => Basement.CollapseAll();
    private void OnSplit(object? sender, SplitterEventArgs e) => DayBook.Write("Splitter", $"{e.FirstSize:0} wide, {Split.ActualFirstSize:0} on the screen");
    private void OnShelfPage(object? sender, EventArgs e) => DayBook.Write("Paginator", $"Page {Shelf.PageIndex + 1}, {Shelf.PageSize} at a time");
    private void OnDestination(object? sender, EventArgs e) => DayBook.Write("Tree select", $"{Where.SelectedKey}");
    private void OnLoaded(object? sender, PickListMovedEventArgs e) => DayBook.Write("Pick list", $"{e.Items.Count} moved, {e.Direction}");
}
