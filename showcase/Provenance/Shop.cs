using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Provenance;

/// <summary>Something for sale. The objects and their dates are real. The prices, reviews and jokes are not.</summary>
public sealed record Product(string Photo, string Name, string Made, string Department, double Price, double? Was, double Rating, int Reviews, string Blurb, string Material, string Delivery, string? Flag = null)
{
    public string PriceText => $"${Price:#,0}";
    public string WasText => Was is { } was ? $"${was:#,0}" : "";
    public string ReviewText => $"{Reviews:#,0}";
    public string File => Photo + ".jpg";
    public bool HasFlag => Flag is not null;
    public string SavingText => Was is { } was ? $"You save ${was - Price:#,0} ({(was - Price) / was:0%})" : "";
}

public sealed record Department(string Name, string Icon, string Photo, string Line);
public sealed record Review(string Who, string When, double Stars, string Title, string Text, int Helpful);
public sealed record StarShare(int Stars, double Share) { public string Text => $"{Share:0}%"; public string Label => $"{Stars} star"; }

public sealed partial class BasketLine(Product product, Shop shop) : ObservableObject
{
    public Product Product { get; } = product;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(TotalText))] private double _quantity = 1;
    partial void OnQuantityChanged(double value) => shop.Count();
    public string TotalText => $"${Product.Price * Quantity:#,0}";
    [RelayCommand] private void Remove() => shop.Remove(this);
}

public sealed partial class Shop : ObservableObject
{
    public const double FreeDeliveryFrom = 5000;

    public static IReadOnlyList<Product> Everything { get; } =
    [
        new("wisteria", "Wisteria table lamp", "New York, 1902–10", "Lighting", 4890, 6200, 4.8, 2341, "Two thousand pieces of leaded glass, hung like a vine over a bronze trunk. Dimmable, in the sense that dusk falls.", "Leaded glass, bronze", "Tomorrow, by 10 am", "Deal of the century"),
        new("peacock", "Peacock table lamp", "New York, about 1902", "Lighting", 3950, null, 4.7, 1108, "Lights a desk and wins the argument about whether the desk needed it.", "Leaded glass, bronze", "Tomorrow"),
        new("basketlamp", "Woven-pattern table lamp", "New York, 1902–10", "Lighting", 2740, 3100, 4.6, 672, "A shade that borrows the geometry of a basket. Warm at the top, warmer underneath.", "Leaded glass, gilt bronze", "Friday"),
        new("turtleback", "Turtleback reading lamp", "New York, 1895–1902", "Lighting", 1290, null, 4.4, 418, "One slab of green glass, thick as a paving stone. Tilts toward whatever you are pretending to read.", "Favrile glass, bronze", "Tomorrow", "Best for small desks"),
        new("teapot-enamel", "Enameled teapot, 0.8 l", "St. Petersburg, 1887–96", "Table", 860, 1040, 4.9, 3127, "Cloisonné flowers on silver gilt. Pours without a drip, provided you do.", "Silver gilt, enamel", "Tomorrow", "Bestseller"),
        new("teapot-blue", "Side-handle teapot with begonias", "Japan, 1897–1914", "Table", 240, null, 4.7, 894, "The handle is on the side because your hand is.", "Porcelain", "Thursday"),
        new("teapot-coral", "Crumpled teapot", "Biloxi, 1897–1900", "Table", 395, null, 4.1, 266, "It arrived like this. It was made like this. Please do not send photographs.", "Glazed earthenware", "Friday", "Not damaged"),
        new("jug-tiger", "Tiger-glaze jug with lid", "England, 1570–73", "Table", 520, 610, 4.5, 540, "Speckled salt glaze and a silver lid that keeps out flies and brothers-in-law.", "Stoneware, silver gilt", "Tomorrow"),
        new("hen", "Hen and chicks serving dish", "Chelsea, about 1755", "Table", 680, null, 4.9, 1873, "Lift the hen, find the soup. The chicks do not detach. We asked.", "Soft-paste porcelain", "Thursday", "Guests will ask"),
        new("roemer", "Green wine glass", "Germany, 1525–50", "Table", 95, null, 4.3, 412, "Bumps on the stem, so greasy fingers can hold on through a second course.", "Glass", "Tomorrow"),
        new("goblet", "Peddler goblet", "Venice style, 1800s", "Table", 310, 380, 4.4, 198, "Teal enamel with a whole procession around the rim. Best seen from the other side of the table.", "Glass, enamel, gilding", "Friday"),
        new("clock-pink", "Pink desk clock", "St. Petersburg, 1905–15", "Clocks", 1450, null, 4.8, 967, "Rhodonite, a white face and no notifications.", "Rhodonite, silver, enamel", "Tomorrow", "Bestseller"),
        new("clock-tower", "Tower clock, 29 cm", "St. Petersburg, about 1913", "Clocks", 3890, null, 4.5, 231, "A whole gatehouse for one mantelpiece.", "Rhodonite, silver, emeralds", "Friday"),
        new("clock-boulle", "Tortoiseshell mantel clock", "Paris, about 1695", "Clocks", 5400, 6900, 4.2, 154, "Loud, golden and nearly always right.", "Tortoiseshell, brass, gilt bronze", "In 2 weeks"),
        new("clock-green", "Nephrite tall clock, miniature", "St. Petersburg, 1908–17", "Clocks", 1980, null, 4.6, 301, "A grandfather clock for people without the grandfather, or the ceiling.", "Nephrite, silver gilt", "Tomorrow"),
        new("chair-green", "Tub armchair in moss velvet", "New York, 1891–93", "Furniture", 1890, 2350, 4.7, 1502, "Low back, wide seat, carved arms. You will say “just for a minute”.", "Prima vera wood, velvet", "Pick a day", "Deal of the century"),
        new("chair-round", "Round-back armchair", "China, 1600s–1700s", "Furniture", 2280, null, 4.8, 733, "Five joints, no nails and a rail that ends exactly where your hands do.", "Huanghuali wood", "Pick a day"),
        new("commode-red", "Two-drawer chest in red lacquer", "Paris, about 1750", "Furniture", 6200, null, 4.5, 188, "The drawers are hidden under the decoration, like most things in 1750.", "Oak, lacquer, gilt bronze", "Pick a day"),
        new("cabinet-black", "Black and gold cabinet", "Paris, about 1765", "Furniture", 7450, 8900, 4.6, 97, "Holds six shirts and the attention of the room.", "Oak, lacquer, marble", "Pick a day", "Last one"),
        new("helmet-close", "Full-face helmet with visor", "Germany, 1560–80", "Workwear", 740, null, 4.6, 2210, "Hinged visor, breathing holes on the side away from the lance.", "Steel", "Tomorrow", "Meets 1560 standard"),
        new("helmet-boat", "Peaked open helmet", "Spain, 1480s–90s", "Workwear", 420, 480, 4.4, 1290, "One piece of steel, no seams, a little point for the rain.", "Steel", "Tomorrow"),
        new("helmet-skull", "Expressive helmet", "Italy, 1600–20", "Workwear", 890, null, 3.9, 645, "Turns up already in a mood. Suits online meetings.", "Steel, leather", "Friday"),
        new("gauntlet", "Work glove, right hand", "Germany, 1560–80", "Workwear", 210, null, 4.0, 377, "Articulated fingers and a bell cuff. The left hand is sold by another museum.", "Steel, brass", "Tomorrow", "One hand only"),
        new("guitar-1697", "Guitar with inlaid neck", "1697", "Music", 3200, null, 4.9, 812, "Ebony, ivory-colored inlay and five pairs of strings. Knows no pop songs, will learn.", "Spruce, ebony, inlay", "Friday"),
        new("guitar-1912", "Concert guitar", "1912", "Music", 2650, null, 4.8, 1440, "The shape everybody copied afterwards.", "Spruce, rosewood", "Tomorrow", "Bestseller"),
        new("violin", "Violin, Cremona", "Cremona, 1693", "Music", 9800, 11500, 5.0, 58, "Broken in for three hundred years by someone else. Case not included.", "Maple, spruce", "By hand", "Last one"),
        new("shoes", "Embroidered shoes with a heel", "1690–1700", "Wardrobe", 340, 420, 4.3, 1967, "Silk flowers, red heel, no left or right. They sort themselves out.", "Silk, leather", "Tomorrow"),
        new("dress", "Walking dress in madder red", "About 1835", "Wardrobe", 1180, null, 4.6, 503, "Sleeves you can hide a letter in. Walks well, sits badly.", "Silk", "Thursday"),
        new("cat", "Bronze cat, sitting", "Egypt, 332–30 BCE", "Objects", 1650, null, 4.9, 4418, "Does not scratch the sofa. Has not blinked since the Ptolemies.", "Bronze", "Tomorrow", "Bestseller"),
        new("vase-peacock", "Fan vase with peacock eyes", "New York, 1893–96", "Objects", 1120, 1390, 4.7, 689, "Goes with nothing you own, and the rest will have to change.", "Favrile glass", "Friday"),
        new("vase-jasper", "Black vase with white figures", "Staffordshire, about 1790", "Objects", 980, null, 4.5, 421, "A copy of a Roman vase, back when copying took four years.", "Jasperware", "Thursday"),
        new("boat", "Inkstand in the shape of a boat", "1800s", "Objects", 450, null, 4.2, 173, "Enamel rowers at the oars, ink below deck. Correspondence, but make it nautical.", "Enamel, gold", "Tomorrow"),
        new("globe", "Celestial globe on a flying horse", "Vienna, 1579", "Objects", 8900, null, 5.0, 36, "Clockwork turns the stars once a day. The horse was not strictly necessary.", "Silver, gilt brass, steel", "By hand"),
    ];

    public static IReadOnlyList<Department> Departments { get; } =
    [
        new("Lighting", "lamp", "peacock.jpg", "Leaded glass and other ways to leave a light on"),
        new("Table", "cooking-pot", "teapot-enamel.jpg", "Pour, serve, be talked about"),
        new("Clocks", "clock", "clock-pink.jpg", "Accurate, more or less"),
        new("Furniture", "sofa", "chair-round.jpg", "Sit where it says do not sit"),
        new("Workwear", "shield", "helmet-boat.jpg", "Head and hand protection in steel"),
        new("Music", "music", "guitar-1912.jpg", "Tuned at the factory, once"),
        new("Wardrobe", "footprints", "shoes.jpg", "Worn at least once"),
        new("Objects", "gem", "cat.jpg", "No use at all"),
    ];

    private static readonly string[] Orders = ["Best match", "Price, low to high", "Price, high to low", "Oldest reviews first", "Rating"];
    public IReadOnlyList<string> Sorts => Orders;

    // What is on the page

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsHome), nameof(IsProduct), nameof(IsCheckout), nameof(IsList))] private string _page = "home";
    public bool IsHome => Page == "home";
    public bool IsProduct => Page == "product";
    public bool IsCheckout => Page == "checkout";
    public bool IsList => Page == "list";

    [ObservableProperty] private string _query = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Heading))] private Department? _department;
    [ObservableProperty] private string _sort = Orders[0];
    [ObservableProperty] private double _least;
    [ObservableProperty] private double _most = 10000;
    [ObservableProperty] private double _leastRating;
    [ObservableProperty] private bool _onlyDeals;
    [ObservableProperty] private bool _onlyTomorrow;
    [ObservableProperty] private bool _isFiltering;

    partial void OnQueryChanged(string value) { if (value.Length > 0 && Page != "list") { Department = null; Page = "list"; } Show(); }
    partial void OnDepartmentChanged(Department? value) => Show();
    partial void OnSortChanged(string value) => Show();
    partial void OnLeastChanged(double value) => Show();
    partial void OnMostChanged(double value) => Show();
    partial void OnLeastRatingChanged(double value) => Show();
    partial void OnOnlyDealsChanged(bool value) => Show();
    partial void OnOnlyTomorrowChanged(bool value) => Show();

    public string Heading => Department?.Name ?? "Everything";
    public ObservableCollection<Product> Found { get; } = [];
    public string FoundText => Found.Count == 1 ? "1 item" : $"{Found.Count} items";
    public bool NothingFound => Found.Count == 0;

    public IReadOnlyList<Product> Deals { get; } = [.. Everything.Where(p => p.Was is not null)];
    public IReadOnlyList<Product> Popular { get; } = [.. Everything.OrderByDescending(p => p.Reviews).Take(8)];

    /// <summary>The deals, as many on a page of the carousel as the window has room for.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(DealPages))] private int _dealsAtOnce = 4;
    public IReadOnlyList<Product[]> DealPages => [.. Deals.Chunk(DealsAtOnce).Where(page => page.Length == DealsAtOnce)];
    public Product Cat { get; } = Everything.First(p => p.Photo == "cat");

    private void Show()
    {
        var found = Everything.Where(p => (Department is null || p.Department == Department.Name) && p.Price >= Least && p.Price <= Most && p.Rating >= LeastRating
            && (!OnlyDeals || p.Was is not null) && (!OnlyTomorrow || p.Delivery.StartsWith("Tomorrow"))
            && Query.Split(' ', StringSplitOptions.RemoveEmptyEntries).All(word => $"{p.Name} {p.Made} {p.Department} {p.Material}".Contains(word, StringComparison.OrdinalIgnoreCase)));
        found = Array.IndexOf(Orders, Sort) switch { 1 => found.OrderBy(p => p.Price), 2 => found.OrderByDescending(p => p.Price), 3 => found.OrderBy(p => p.Reviews), 4 => found.OrderByDescending(p => p.Rating), _ => found };
        Found.Clear(); foreach (var product in found) Found.Add(product);
        OnPropertyChanged(nameof(FoundText)); OnPropertyChanged(nameof(NothingFound));
    }

    // One product

    [ObservableProperty] private Product _product = Everything[0];
    [ObservableProperty] private double _productQuantity = 1;
    [ObservableProperty] private bool _isWrapped;
    public IReadOnlyList<Product> GoesWith => [.. Everything.Where(p => p != Product).OrderBy(p => p.Department == Product.Department ? 0 : 1).ThenBy(p => Math.Abs(p.Price - Product.Price)).Take(4)];
    public IReadOnlyList<StarShare> Shares
    {
        get { var five = Math.Round((Product.Rating - 3.6) / 1.4 * 78 + 14); var four = Math.Round((100 - five) * 0.62); var three = Math.Round((100 - five - four) * 0.55); var two = Math.Round((100 - five - four - three) * 0.5); return [new(5, five), new(4, four), new(3, three), new(2, two), new(1, 100 - five - four - three - two)]; }
    }
    public IReadOnlyList<Review> ProductReviews { get; } =
    [
        new("Ottoline", "last Tuesday", 5, "Exactly as in the case", "Looked at it through glass for eleven years. It is the same size without the glass.", 214),
        new("B. Harrow", "in March", 4, "Good, but the box", "Came in a crate marked FRAGILE and then a second crate marked I MEAN IT. Took an hour to open.", 96),
        new("Marguerite D.", "two years ago", 3, "My aunt had one", "Hers was better. She said so. Otherwise no complaints.", 71),
    ];

    partial void OnProductChanged(Product value) { ProductQuantity = 1; OnPropertyChanged(nameof(GoesWith)); OnPropertyChanged(nameof(Shares)); }

    // The basket

    public ObservableCollection<BasketLine> Basket { get; } = [];
    [ObservableProperty] private bool _isBasketOpen;
    public int BasketCount => (int)Basket.Sum(line => line.Quantity);
    public double Subtotal => Basket.Sum(line => line.Product.Price * line.Quantity);
    public string SubtotalText => $"${Subtotal:#,0}";
    public string DeliveryText => Subtotal >= FreeDeliveryFrom ? "Free" : "$45";
    public string TotalText => $"${Subtotal + (Subtotal >= FreeDeliveryFrom || Subtotal == 0 ? 0 : 45):#,0}";
    public double FreeProgress => Math.Min(100, Subtotal / FreeDeliveryFrom * 100);
    public string FreeText => Subtotal >= FreeDeliveryFrom ? "Delivery is free, with two people and a blanket." : $"${FreeDeliveryFrom - Subtotal:#,0} more and delivery is free.";
    public bool IsBasketEmpty => Basket.Count == 0;
    public bool HasBasket => Basket.Count > 0;
    public event Action<string>? Said;

    public void Count() { foreach (var name in new[] { nameof(BasketCount), nameof(Subtotal), nameof(SubtotalText), nameof(DeliveryText), nameof(TotalText), nameof(FreeProgress), nameof(FreeText), nameof(IsBasketEmpty), nameof(HasBasket) }) OnPropertyChanged(name); }
    public void Remove(BasketLine line) { Basket.Remove(line); Count(); }

    private void Put(Product product, double quantity)
    {
        if (Basket.FirstOrDefault(line => line.Product == product) is { } line) line.Quantity += quantity; else Basket.Add(new BasketLine(product, this) { Quantity = quantity });
        Count();
    }

    public event Action? Moved;
    private void Go(string page) { IsBasketOpen = false; IsFiltering = false; Page = page; Moved?.Invoke(); }

    [RelayCommand] private void Home() { Query = ""; Department = null; Go("home"); }
    [RelayCommand] private void OpenDepartment(Department? department) { Query = ""; Department = department; Go("list"); }
    [RelayCommand] private void Open(Product product) { Product = product; Go("product"); }
    [RelayCommand] private void Add(Product product) { Put(product, 1); Said?.Invoke($"{product.Name} is in your basket"); }
    [RelayCommand] private void AddThis() { Put(Product, ProductQuantity); IsBasketOpen = true; }
    [RelayCommand] private void ShowBasket() => IsBasketOpen = true;
    [RelayCommand] private void Filter() => IsFiltering = !IsFiltering;
    [RelayCommand] private void ClearFilters() { Query = ""; Least = 0; Most = 10000; LeastRating = 0; OnlyDeals = OnlyTomorrow = false; }

    // Paying

    [ObservableProperty] private int _step;
    [ObservableProperty] private string _orderNumber = "";
    [ObservableProperty] private DateTimeOffset? _deliveryDay = DateTimeOffset.Now.Date.AddDays(3);
    public bool IsOrdered => OrderNumber.Length > 0;
    partial void OnOrderNumberChanged(string value) => OnPropertyChanged(nameof(IsOrdered));
    [RelayCommand] private void Checkout() { Step = 0; OrderNumber = ""; Go("checkout"); }
    public void Order() { OrderNumber = "PR-" + (1870 + Basket.Count * 7) + "-" + (int)(Subtotal % 997); Basket.Clear(); Count(); }

    public Shop()
    {
        Show();
        if (Gallery.Platform.Query.TryGetValue("product", out var photo) && Everything.FirstOrDefault(p => p.Photo == photo) is { } product) Open(product);
    }
}
