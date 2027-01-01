using System.Collections.ObjectModel;

namespace Mislaid.Data;

public sealed record Entry(string Time, string Who, string What);

/// <summary>Writes down what the controls report, newest first, so that an event is something you can see.</summary>
public static class DayBook
{
    public static ObservableCollection<Entry> Entries { get; } = [];

    public static void Write(string who, string what)
    {
        // A value that changes while something is dragged replaces its own line.
        if (Entries.Count > 0 && Entries[0].Who == who) Entries[0] = new(Now, who, what);
        else Entries.Insert(0, new(Now, who, what));
        while (Entries.Count > 60) Entries.RemoveAt(60);
    }

    public static bool Has(string who, string part) => Entries.Any(entry => entry.Who == who && entry.What.Contains(part, StringComparison.OrdinalIgnoreCase));
    private static string Now => DateTime.Now.ToString("HH:mm:ss");
}
