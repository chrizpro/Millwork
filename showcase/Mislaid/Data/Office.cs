using System.Collections.ObjectModel;

namespace Mislaid.Data;

/// <summary>Everything in the building. The same 248 things every time the app starts.</summary>
public static class Office
{
    /// <summary>A fixed day, so that pictures and checks do not change overnight.</summary>
    public static readonly DateTimeOffset Today = new(2026, 11, 18, 0, 0, 0, TimeZoneInfo.Local.GetUtcOffset(new DateTime(2026, 11, 18)));
    public static readonly string[] Kinds = ["Umbrella", "Bag", "Clothing", "Music", "Valuables", "Books", "Sport", "Beyond us"];
    public static readonly string[] Places = ["Platform 1", "Platform 4", "Platform 9", "Waiting room", "Night train", "Café", "Taxi rank", "Escalator B"];
    private static readonly string[] Finders = ["Ines Aalto", "Tomas Brandt", "Priya Nair", "Oke Adeyemi", "Lena Voss", "Marek Dvořák"];

    private static readonly (string Kind, string Picto, string What, double Grams, decimal Worth, bool Fragile)[] Things =
    [
        ("Umbrella", "umbrella", "Black umbrella, bent rib", 420, 6, false), ("Umbrella", "umbrella", "Umbrella with a duck handle", 510, 34, false),
        ("Umbrella", "umbrella", "Child’s umbrella, frog eyes", 260, 9, false), ("Umbrella", "umbrella", "Golf umbrella, bank logo", 690, 12, false),
        ("Bag", "backpack", "Green rucksack, one strap", 1900, 45, false), ("Bag", "briefcase", "Briefcase, locked, humming", 3100, 180, true),
        ("Bag", "package", "Parcel tied with string", 840, 20, true), ("Bag", "wallet", "Wallet with a pressed flower", 130, 60, false),
        ("Clothing", "shirt", "Left glove, red wool", 40, 4, false), ("Clothing", "shirt", "Wedding suit, still warm", 1500, 320, false),
        ("Clothing", "footprints", "One tap shoe", 380, 28, false), ("Clothing", "crown", "Paper crown, worn twice", 15, 1, false),
        ("Music", "guitar", "Ukulele, three strings", 520, 70, true), ("Music", "drum", "Snare drum, no sticks", 3900, 140, false),
        ("Music", "music", "Tuba, dented by a door", 9400, 1650, false), ("Music", "headphones", "Headphones, still playing", 240, 110, false),
        ("Valuables", "watch", "Watch, nine minutes fast", 85, 240, true), ("Valuables", "gem", "Ring engraved “sorry, Jan”", 6, 900, true),
        ("Valuables", "key-round", "Eleven keys, one door", 210, 5, false), ("Valuables", "camera", "Camera with one photo left", 610, 380, true),
        ("Books", "book-open", "Library book, due in 1987", 460, 3, false), ("Books", "notebook-pen", "Diary, first page only", 190, 2, false),
        ("Sport", "trophy", "Trophy for coming second", 1200, 15, true), ("Sport", "bike", "Front wheel of a bicycle", 1400, 40, false),
        ("Beyond us", "fish", "Goldfish in a jar, fed", 1800, 5, true), ("Beyond us", "bird", "Decoy duck, signed", 730, 55, false),
        ("Beyond us", "glasses", "False teeth in a glasses case", 95, 0, true), ("Beyond us", "snowflake", "Snow globe of this station", 480, 18, true),
        ("Sport", "ruler", "Fencing sword, tip missing", 770, 160, false), ("Bag", "baby", "Pushchair, empty, thankfully", 7800, 210, false),
        ("Books", "ticket", "Season ticket to nowhere", 5, 0, false),
    ];

    public static ObservableCollection<LostItem> Items { get; } = [.. Enumerable.Range(0, 248).Select(Make)];

    private static LostItem Make(int i)
    {
        var random = new Random(i * 7919 + 17); var thing = Things[i % Things.Length];
        var days = i < 14 ? 0 : (int)(i * 0.42) + random.Next(3);
        var found = Today.AddDays(-days).AddHours(6 + (i < 14 ? 13 - i : random.Next(17))).AddMinutes(random.Next(12) * 5);
        var fate = days > 90 ? Fate.Auction : random.Next(10) switch { 0 or 1 => Fate.Returned, 2 => Fate.Claimed, _ => Fate.OnShelf };
        if (i < 14) fate = Fate.OnShelf;
        return new LostItem
        {
            Tag = $"{(char)('A' + thing.Kind.Length % 7)}{4980 - i * 7:0000}", Kind = thing.Kind, Picto = thing.Picto, What = thing.What,
            FoundAt = Places[random.Next(Places.Length)], Found = found, Grams = thing.Grams, IsFragile = thing.Fragile, Worth = thing.Worth + random.Next(4),
            Finder = Finders[random.Next(Finders.Length)], Shelf = $"{(char)('A' + Array.IndexOf(Kinds, thing.Kind))}{1 + random.Next(6)}", Fate = fate,
        };
    }

    public static LostItem? Find(string? tag) => Items.FirstOrDefault(item => string.Equals(item.Tag, tag, StringComparison.OrdinalIgnoreCase));
}
