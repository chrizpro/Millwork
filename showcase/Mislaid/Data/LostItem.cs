using CommunityToolkit.Mvvm.ComponentModel;

namespace Mislaid.Data;

public enum Fate { OnShelf, Claimed, Returned, Auction }

/// <summary>One thing somebody left behind.</summary>
public partial class LostItem : ObservableObject
{
    public required string Tag { get; init; }
    public required string Kind { get; init; }
    public required string Picto { get; init; }
    public required string FoundAt { get; init; }
    public required DateTimeOffset Found { get; init; }
    public required double Grams { get; init; }
    public bool IsFragile { get; init; }
    public string Finder { get; init; } = "";

    [ObservableProperty] private string _what = "";
    [ObservableProperty] private string _shelf = "";
    [ObservableProperty] private decimal _worth;
    [ObservableProperty] private string _notes = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(FateText))] private Fate _fate;

    public string FateText => Fate switch { Fate.OnShelf => "On the shelf", Fate.Claimed => "Claimed", Fate.Returned => "Given back", _ => "To auction" };
    public int DaysHere => (int)(Office.Today - Found.Date).TotalDays;
    /// <summary>Things are kept for ninety days.</summary>
    public int DaysLeft => Math.Max(0, 90 - DaysHere);
    public string FoundText => Found.ToString("d MMM, HH:mm");
    public string Weight => Grams >= 1000 ? $"{Grams / 1000:0.#} kg" : $"{Grams:0} g";
    public LostItem Copy() => new() { Tag = Tag, Kind = Kind, Picto = Picto, FoundAt = FoundAt, Found = Found, Grams = Grams, IsFragile = IsFragile, Finder = Finder, What = What, Shelf = Shelf, Worth = Worth, Notes = Notes, Fate = Fate };
    public void Take(LostItem from) { What = from.What; Shelf = from.Shelf; Worth = from.Worth; Notes = from.Notes; Fate = from.Fate; }
    public override string ToString() => $"{Tag} {What}";
}
