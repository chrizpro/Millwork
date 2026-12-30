using System.Collections.ObjectModel;
using AvaloniaControls.Kit.Controls;

namespace MyApp;

#region feed
public sealed record Message(int Id, string Text);

public sealed class InboxViewModel : IDisposable
{
    public DataCollectionModel Messages { get; }

    public InboxViewModel(Func<DataGridQuery, CancellationToken, Task<DataGridPage>> loadMessages)
    {
        Messages = new DataCollectionModel
        {
            PageSize = 20,
            ItemKeySelector = item => ((Message)item).Id,
            DataSource = loadMessages,
        };
    }

    public Task OpenAsync() => Messages.ReloadAsync();
    public Task ShowOlderAsync() => Messages.HasNextPage ? Messages.LoadNextAsync() : Task.CompletedTask;

    public void Dispose() => Messages.Dispose();
}
#endregion

public static class ModelExamples
{
    public static HierarchyModel Outline()
    {
        #region outline
        var outline = new HierarchyModel { SelectionMode = HierarchySelectionMode.Single };
        var guide = new HierarchyNode("guide", "Guide");
        guide.Children.Add(new HierarchyNode("guide/start", "Getting started"));
        guide.Children.Add(new HierarchyNode("guide/theming", "Theming"));
        outline.Roots.Add(guide);

        outline.ExpandedKeys.Add("guide");
        outline.SearchText = "them";   // Rows: Guide, Theming
        #endregion
        return outline;
    }

    public static EditSession<Profile> Edit(Profile profile, Func<Profile, CancellationToken, Task<string?>> save)
    {
        #region session
        var session = new EditSession<Profile>(profile, value => value with { })
        {
            AreEqual = (draft, accepted) => draft == accepted,
            ValidateAsync = (draft, _) => Task.FromResult(draft.Name.Length == 0 ? "Enter a name." : null),
            SaveDraftAsync = save,
        };
        #endregion
        return session;
    }

    public static IEnumerable<Project> Affordable(IEnumerable<Project> projects)
    {
        #region filter
        var budget = new ColumnFilter(FilterJoin.And,
        [
            new FilterRule(FilterOperator.Between,
                FilterValue.Parse(FilterValueKind.Number, "100"),
                FilterValue.Parse(FilterValueKind.Number, "500")),
        ]);

        var affordable = projects.Where(project => budget.Matches(project.Budget));
        #endregion
        return affordable;
    }
}

public sealed record Profile
{
    public string Name { get; set; } = "";
}

public sealed record Project(string Name, double Budget);

#region scale
/// <summary>Gives the low end of the track more room, down to zero, which a logarithm cannot reach.</summary>
public sealed class SquareRootScale : ISliderScale
{
    public double ToPosition(double value, double minimum, double maximum) =>
        Math.Sqrt(Math.Clamp((value - minimum) / (maximum - minimum), 0, 1));

    public double FromPosition(double position, double minimum, double maximum) =>
        minimum + position * position * (maximum - minimum);
}
#endregion
