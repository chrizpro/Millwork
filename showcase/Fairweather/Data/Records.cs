using CommunityToolkit.Mvvm.ComponentModel;
using Fairweather.Sky;

namespace Fairweather.Data;

public enum OrderStatus { Brewing, Aloft, Delivered, Overdue, Called_off }

public sealed record Client(string Name, string Place, string Initials, string Kind);

/// <summary>One order for weather. Editable cells write straight back to it.</summary>
public sealed partial class WeatherOrder : ObservableObject
{
    public required int Number { get; init; }
    public required Client Client { get; init; }
    public required WeatherRecipe Recipe { get; init; }
    public required string Glyph { get; init; }
    public required DateTimeOffset Due { get; init; }
    public required IReadOnlyList<double> Pressure { get; init; }
    [ObservableProperty] private string _place = "";
    [ObservableProperty] private decimal _price;
    [ObservableProperty] private double _drama;
    [ObservableProperty] private double _progress;
    [ObservableProperty] private OrderStatus _status;
    public string Weather => Recipe.Name;
    public string DueText => Due.ToString("d MMM, HH:mm", System.Globalization.CultureInfo.InvariantCulture);
    public string OrderedText => Due.AddDays(-9).ToString("d MMM", System.Globalization.CultureInfo.InvariantCulture);
    public string StatusText => Status.ToString().Replace('_', ' ');
    partial void OnStatusChanged(OrderStatus value) => OnPropertyChanged(nameof(StatusText));
}

public sealed record Message(string From, string Initials, string Subject, string Body, string Time, bool IsUnread, string Glyph);

public sealed record CloudKind(string Name, string Latin, string Family, string Altitude, string Note, double Rating, WeatherRecipe Recipe, double Seed);

public sealed record Ingredient(string Name, string Glyph) { public override string ToString() => Name; }

/// <summary>The company's books. Invented, but the same every time.</summary>
public static class Records
{
    public static readonly DateTimeOffset Today = new(DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified), TimeSpan.Zero);

    public static IReadOnlyList<Client> Clients { get; } =
    [
        new("Halloran Lighthouse", "Cape Splinter", "HL", "Coastal"), new("The Umbrella Guild", "Lower Drenching", "UG", "Trade"),
        new("Ines Okonkwo", "Hollyhock Lane", "IO", "Private"), new("Kite Club No. 9", "Gorse Down", "KC", "Leisure"),
        new("Vole & Daughters Vineyard", "Saint-Averil", "VD", "Farming"), new("Opera on the Lake", "Bregmoor", "OL", "Theatre"),
        new("Moss Museum", "Fenwick Under", "MM", "Culture"), new("Sable Ski Lift", "Mount Tern", "SS", "Leisure"),
        new("Priya Lindqvist", "Harbour Steps", "PL", "Private"), new("Dune Rail", "Ochre Junction", "DR", "Transport"),
        new("Snail Racing Board", "Little Puddling", "SR", "Sport"), new("The Brass Weathervane", "Tilbury Cross", "BW", "Hospitality"),
        new("Night Garden Trust", "Lantern Hill", "NG", "Culture"), new("Tomasz Adeyemi", "Quay 4", "TA", "Private"),
    ];

    private static readonly string[] Glyphs = ["sunset", "sun", "cloud-drizzle", "cloud-lightning", "cloud-snow", "rainbow", "cloud-fog", "moon-star", "moon", "wind"];

    public static string GlyphFor(WeatherRecipe recipe) { for (var i = 0; i < WeatherRecipe.House.Count; i++) if (WeatherRecipe.House[i].Name == recipe.Name) return Glyphs[i]; return "sparkles"; }

    public static List<WeatherOrder> Orders(int count = 240)
    {
        var random = new Random(41); var list = new List<WeatherOrder>();
        for (var i = 0; i < count; i++)
        {
            var client = Clients[random.Next(Clients.Count)]; var recipe = WeatherRecipe.House[random.Next(WeatherRecipe.House.Count)];
            var due = Today.AddDays(random.Next(-24, 40)).AddHours(random.Next(5, 22));
            var status = due < Today ? random.Next(9) switch { 0 => OrderStatus.Overdue, 1 => OrderStatus.Called_off, _ => OrderStatus.Delivered } : random.Next(3) == 0 ? OrderStatus.Aloft : OrderStatus.Brewing;
            var level = 990 + random.NextDouble() * 30;
            list.Add(new WeatherOrder
            {
                Number = 7301 + i, Client = client, Recipe = recipe, Glyph = GlyphFor(recipe), Due = due, Place = client.Place,
                Price = Math.Round((decimal)(80 + Math.Pow(random.NextDouble(), 2) * 5400) / 5) * 5, Drama = random.Next(1, 11) / 2d, Status = status,
                Progress = status switch { OrderStatus.Delivered => 100, OrderStatus.Aloft => random.Next(45, 96), OrderStatus.Brewing => random.Next(4, 45), OrderStatus.Overdue => random.Next(60, 90), _ => 0 },
                Pressure = Enumerable.Range(0, 14).Select(_ => level += random.NextDouble() * 9 - 4.5).ToArray(),
            });
        }
        return list;
    }

    public static IReadOnlyList<Message> Mail { get; } =
    [
        new("Halloran Lighthouse", "HL", "The fog was too good", "Lovely thick batch, but we have now misplaced the lighthouse itself. Could you thin it by a third?", "9:42", true, "cloud-fog"),
        new("Snail Racing Board", "SR", "Drizzle for the finals", "The course needs to be glossy by noon. Last year's drizzle was a touch enthusiastic and we lost the front runner.", "9:10", true, "cloud-drizzle"),
        new("Ines Okonkwo", "IO", "My sunset arrived beige", "I ordered apricot. I have attached a photograph and, for comparison, an apricot.", "8:55", true, "sunset"),
        new("Opera on the Lake", "OL", "Thunder cue, act three", "Can it land on the second trombone? The first one flinches.", "Yesterday", false, "cloud-lightning"),
        new("Kite Club No. 9", "KC", "Thank you for the wind", "All nineteen members got airborne. Eighteen of them had planned to.", "Yesterday", false, "wind"),
        new("Moss Museum", "MM", "Standing order: damp", "Please continue the damp. The moss has never been happier and visitors have stopped asking where to sit.", "Tue", false, "droplets"),
        new("Priya Lindqvist", "PL", "Rainbow for a proposal", "They said yes before it finished loading. Keep it, or give it to someone who needs one.", "Mon", false, "rainbow"),
    ];

    public static IReadOnlyList<Ingredient> Pantry { get; } =
    [
        new("Sea mist", "waves"), new("Warm front", "thermometer"), new("Loose feathers", "feather"), new("Static", "zap"), new("Pond steam", "droplets"),
        new("Mountain shade", "mountain"), new("Lost umbrellas", "umbrella"), new("Leaf rustle", "leaf"), new("Moonlight", "moon"), new("Ember glow", "flame"), new("Kettle vapor", "coffee"), new("Bird gossip", "bird"),
    ];

    public static IReadOnlyList<CloudKind> Clouds { get; } = BuildClouds();

    private static List<CloudKind> BuildClouds()
    {
        (string Name, string Latin, string Family, string Altitude, string Note, double Rating, WeatherRecipe Recipe)[] kinds =
        [
            ("Sunday Loaf", "Cumulus panis", "Puffs", "1,200 m", "Rises slowly, keeps for a week. Best seen lying down.", 4.5, new("", 11, .46)),
            ("Apricot Shelf", "Stratus armeniaca", "Sheets", "2,400 m", "Only sold in the last hour of the day.", 5, new("", 17.8, .55)),
            ("Old Grudge", "Nimbus rancor", "Storms", "900 m", "Has been building since lunch and would like you to ask why.", 4, new("", 15, .92, Rain: .7, Thunder: .8)),
            ("Lace Curtain", "Cirrus reticulata", "Wisps", "8,000 m", "So thin it is mostly an opinion.", 3.5, new("", 9, .24, Wind: .8)),
            ("Violet Hour", "Altocumulus viola", "Sheets", "3,100 m", "Pairs well with porches and unfinished conversations.", 4.5, new("", 19.5, .5, Sunset: Avalonia.Media.Color.FromRgb(0xB0, 0x62, 0xFF))),
            ("Pillow Fight", "Cumulus pugna", "Puffs", "1,500 m", "Sheds. Bring a coat you do not mind.", 4, new("", 10, .62, Snow: .5)),
            ("Lantern Smoke", "Stratus lucerna", "Sheets", "600 m", "Drifts in after dark and minds its own business.", 3, new("", 22, .5, Fog: .4)),
            ("Peppermint Front", "Cirrus mentha", "Wisps", "6,700 m", "Cools a room from outside it.", 4, new("", 13, .4, Sunset: Avalonia.Media.Color.FromRgb(0x7C, 0xF2, 0xD0))),
            ("The Understudy", "Cumulus minor", "Puffs", "1,000 m", "Knows every other cloud's part and waits.", 3.5, new("", 7.2, .38)),
            ("Northern Post", "Aurora epistola", "Lights", "110 km", "Arrives green, signed for by nobody.", 5, new("", 23.4, .1, Aurora: 1)),
            ("Coal Scuttle", "Nimbus carbo", "Storms", "1,100 m", "Heavier than it looks. It looks heavy.", 3, new("", 12.5, 1, Rain: .4)),
            ("Second Wind", "Cirrus iterum", "Wisps", "7,200 m", "Turns up just as you were about to go home.", 4.5, new("", 18.4, .35, Wind: 1)),
        ];
        return kinds.Select((k, i) => new CloudKind(k.Name, k.Latin, k.Family, k.Altitude, k.Note, k.Rating, k.Recipe with { Name = k.Name }, 9 + i * 7.3)).ToList();
    }
}
