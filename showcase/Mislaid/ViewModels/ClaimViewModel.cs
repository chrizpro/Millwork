using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mislaid.Data;

namespace Mislaid.ViewModels;

public sealed record Trait(string Name, string Group, bool IsAllowed = true) { public override string ToString() => Name; }
public sealed record KindChoice(string Name, string Picto) { public override string ToString() => Name; }

public partial class ClaimViewModel() : PageViewModel("claim", "Make a claim", "Claim", "clipboard-list")
{
    [ObservableProperty] private string? _name;
    [ObservableProperty] private string? _phone;
    [ObservableProperty] private string? _secret;
    [ObservableProperty] private KindChoice? _kind;
    [ObservableProperty] private double _worth = 40;
    [ObservableProperty] private double _missed = 1;
    [ObservableProperty] private double _fondness = 2.25;
    [ObservableProperty] private double _temper = 3;
    [ObservableProperty] private DateTimeOffset? _pickUp;
    [ObservableProperty] private TimeSpan? _at;
    [ObservableProperty] private string? _story;
    [ObservableProperty] private bool _isSigned;
    [ObservableProperty] private bool _isFiled;
    [ObservableProperty] private string _outcome = "";
    public int Filed { get; private set; }

    public IReadOnlyList<KindChoice> Kinds { get; } =
        [new("Umbrella", "umbrella"), new("Bag", "backpack"), new("Clothing", "shirt"), new("Music", "music"), new("Valuables", "gem"), new("Books", "book-open"), new("Sport", "trophy"), new("Beyond us", "package-open")];

    private static readonly Trait[] Traits =
    [
        new("Keys", "Pockets"), new("Loose change", "Pockets"), new("Half a sandwich", "Pockets"), new("A letter, unopened", "Pockets"),
        new("Initials inside", "Marks"), new("A burn from an iron", "Marks"), new("Someone else’s name", "Marks"),
        new("Bees", "We would rather not", false), new("A sleeping cat", "We would rather not", false),
    ];

    /// <summary>Looks in the back room, which takes a moment. The room is locked for anyone who asks about gold.</summary>
    public async Task<IReadOnlyList<object>> FindTraitsAsync(string typed, CancellationToken token)
    {
        await Task.Delay(160, token);
        if (typed.Contains("gold", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Everyone says gold. Try again.");
        return [.. Traits.Where(t => t.Name.Contains(typed, StringComparison.OrdinalIgnoreCase))];
    }

    [RelayCommand]
    private async Task File()
    {
        await Task.Delay(200); Filed++; IsFiled = true; Outcome = $"Claim {Filed} is filed for {Name}. We will look on {PickUp:d MMMM}.";
        DayBook.Write("Form", Outcome);
    }

    [RelayCommand] private void Sign(string? who) => DayBook.Write("Slide to confirm", $"Signed: {who}");
    [RelayCommand] private void Another() { IsFiled = false; IsSigned = false; }
}
