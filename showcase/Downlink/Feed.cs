using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Downlink;

/// <summary>A member. The distances are real, rounded. The personalities are made up.</summary>
public sealed partial class Member(string name, string handle, string face, string place, TimeSpan light, string bio, string cover, string since) : ObservableObject
{
    public string Name { get; } = name;
    public string Handle { get; } = "@" + handle;
    public string Face { get; } = face + ".jpg";
    public string Place { get; } = place;
    /// <summary>How long light takes from there to Earth.</summary>
    public TimeSpan Light { get; } = light;
    public string Bio { get; } = bio;
    public string Cover { get; } = cover + ".jpg";
    public string Since { get; } = since;
    public string LightText => Words(Light);
    [ObservableProperty, NotifyPropertyChangedFor(nameof(FollowText))] private bool _isFollowed;
    public string FollowText => IsFollowed ? "Following" : "Follow";

    public static string Words(TimeSpan time) => time.TotalHours >= 1 ? $"{(int)time.TotalHours} h {time.Minutes} min" : time.TotalMinutes >= 1 ? $"{time.TotalMinutes:0} min" : time.TotalSeconds >= 1 ? $"{time.TotalSeconds:0.#} s" : "no time at all";
}

public sealed partial class Choice(string text, int votes, Poll poll) : ObservableObject
{
    public string Text { get; } = text;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Share), nameof(ShareText))] private int _votes = votes;
    [ObservableProperty] private bool _isMine;
    public double Share => poll.HasVoted ? 100d * Votes / poll.Total : 0;
    public string ShareText => poll.HasVoted ? $"{Share:0}%" : "";
    public bool HasVoted => poll.HasVoted;
    [RelayCommand] private void Vote() => poll.Vote(this);
    public void Refresh() { OnPropertyChanged(nameof(HasVoted)); OnPropertyChanged(nameof(Share)); OnPropertyChanged(nameof(ShareText)); }
}

public sealed partial class Poll : ObservableObject
{
    public Poll(params (string Text, int Votes)[] choices) => Choices = [.. choices.Select(c => new Choice(c.Text, c.Votes, this))];
    public IReadOnlyList<Choice> Choices { get; }
    [ObservableProperty] private bool _hasVoted;
    public int Total => Choices.Sum(c => c.Votes);
    public string TotalText => $"{Total:#,0} votes";
    public void Vote(Choice choice)
    {
        if (HasVoted) return;
        HasVoted = true; choice.Votes++; choice.IsMine = true; foreach (var each in Choices) each.Refresh(); OnPropertyChanged(nameof(TotalText));
    }
}

public sealed record Reply(Member By, string Text, string When);

public sealed partial class Post(Member by, string text, string when, int likes, int echoes, string[]? photos = null, Poll? poll = null, params Reply[] replies) : ObservableObject
{
    public Member By { get; } = by;
    public string Text { get; } = text;
    public string When { get; } = when;
    public IReadOnlyList<string> Photos { get; } = [.. (photos ?? []).Select(p => p + ".jpg")];
    public string? First => Photos.Count > 0 ? Photos[0] : null;
    public string? Second => Photos.Count > 1 ? Photos[1] : null;
    public bool HasPhotos => Photos.Count > 0;
    public bool HasPair => Photos.Count > 1;
    public Poll? Poll { get; } = poll;
    public IReadOnlyList<Choice> Choices => Poll?.Choices ?? [];
    public bool HasPoll => Poll is not null;
    public ObservableCollection<Reply> Replies { get; } = [.. replies];
    public string RepliesText => Replies.Count == 0 ? "" : Replies.Count.ToString();
    public string SignalText => By.Light.TotalSeconds < 2 ? "Practically next door" : $"Took {By.LightText} to get here";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(LikesText))] private bool _isLiked;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(EchoesText))] private bool _isEchoed;
    [ObservableProperty] private bool _isSaved;
    [ObservableProperty] private bool _isTravelling;
    [ObservableProperty] private double _travelled;
    public string LikesText => Short(likes + (IsLiked ? 1 : 0));
    public string EchoesText => Short(echoes + (IsEchoed ? 1 : 0));
    private static string Short(int n) => n >= 1_000_000 ? $"{n / 1e6:0.0}M" : n >= 10_000 ? $"{n / 1e3:0}K" : n >= 1000 ? $"{n / 1e3:0.0}K" : n.ToString();
    public void Answer(Reply reply) { Replies.Add(reply); OnPropertyChanged(nameof(RepliesText)); }
}

public sealed record Trend(string Tag, string Line);
public sealed record Note(Member By, string Icon, string Text, string When, bool IsNew);
public sealed record Dish(string Place, string Talking, IReadOnlyList<double> Signal, string Rate);
public sealed record Tile(string Photo, Post Post);

public sealed partial class Feed : ObservableObject
{
    private static TimeSpan M(double minutes) => TimeSpan.FromMinutes(minutes);
    private static readonly Member Voyager = new("Voyager 1", "voyager1", "voyager", "Interstellar space", M(23 * 60 + 38), "Left in 1977. Still going. No, I cannot turn around.", "dot", "September 1977");
    private static readonly Member Juno = new("Juno", "juno", "juno", "Around Jupiter", M(43), "Fifty-three days per lap. I only come close for a couple of hours, and I make them count.", "jupiter-pole", "August 2011");
    private static readonly Member Curiosity = new("Curiosity", "curiosity", "curiosity-face", "Gale crater, Mars", M(12.6), "Geologist. Six wheels, one good arm, holes in my shoes.", "mars-curiosity", "November 2011");
    private static readonly Member Percy = new("Perseverance", "perseverance", "perseverance", "Jezero crater, Mars", M(12.6), "Collecting rocks for somebody who has not left home yet.", "mars-dunes", "July 2020");
    private static readonly Member Ginny = new("Ingenuity", "ingenuity", "heli-face", "Jezero crater, Mars", M(12.6), "Five flights were planned. I did seventy-two. Retired, with a view.", "mars-heli", "July 2020");
    private static readonly Member Cassini = new("Cassini", "cassini", "cassini", "Part of Saturn", M(79), "This account is remembered. Last signal: 15 September 2017.", "saturn-day", "October 1997");
    private static readonly Member Horizons = new("New Horizons", "newhorizons", "pluto", "Past the Kuiper belt", M(8 * 60 + 40), "Nine and a half years for one afternoon at Pluto. Would do it again.", "pluto", "January 2006");
    private static readonly Member Webb = new("Webb", "webb", "cliffs", "1.5 million km out", TimeSpan.FromSeconds(5), "I see heat. Please stop asking if it is cold here.", "cliffs", "December 2021");
    private static readonly Member Hubble = new("Hubble", "hubble", "pillars", "Low Earth orbit", TimeSpan.FromSeconds(0.002), "Had glasses fitted in 1993. Never looked back. Looked everywhere else.", "mystic", "April 1990");
    private static readonly Member Sdo = new("Sun Watch", "sdo", "sun", "Earth orbit", TimeSpan.FromSeconds(0.12), "I stare at the Sun so you do not have to.", "sun-lines", "February 2010");
    private static readonly Member Lro = new("Lunar Recon", "lro", "earthrise", "Around the Moon", TimeSpan.FromSeconds(1.3), "Mapping the neighbor's roof since 2009.", "earthrise", "June 2009");
    private static readonly Member Me = new("You", "ground", "dot", "Earth", TimeSpan.Zero, "Ground crew.", "earthrise", "today");

    public Member Self => Me;
    public ObservableCollection<Post> Posts { get; } =
    [
        new(Juno, "Came round the south side this morning and the storms were all out at once. Eight of them, holding hands. I had eleven minutes and used every one.", "2 h", 48210, 9120, ["jupiter-swirl"], null,
            new Reply(Cassini, "Mine had six sides and I miss it.", "1 h"), new Reply(Hubble, "I can see it from my house.", "48 min")),
        new(Voyager, "Does anybody else hear humming?", "yesterday", 912400, 301200, null, null, new Reply(Horizons, "Not yet. Save me a seat.", "8 h"), new Reply(Curiosity, "You say this every year.", "11 h")),
        new(Webb, "Baby pictures. These stars are so young they have not blown their dust off yet. The orange part is a cliff, about seven light-years tall. Do not go hiking there.", "3 h", 384000, 88100, ["cliffs"]),
        new(Curiosity, "Fourteen years on this hill. Which wheel do I look at first tomorrow?", "5 h", 20400, 1800, null, new Poll(("Front left, the one with the holes", 8210), ("Middle right, also holes", 5120), ("Look up instead", 14900))),
        new(Percy, "Left: dunes on the way in. Right: the same planet, but frosted. No filter, apart from the filters.", "6 h", 31800, 4400, ["mars-dunes", "mars-frost"]),
        new(Cassini, "From the archive: the day I turned round behind Saturn and took everybody's picture at once. You are the pixel under the rings, lower right. You looked great.", "remembered", 1204000, 640000, ["saturn-day"], null, new Reply(Voyager, "I have one of those too.", "2 h")),
        new(Sdo, "Quiet day. One small hole, larger than Jupiter. Nothing to worry about. Wear a hat.", "12 min", 15200, 2100, ["sun-lines"]),
        new(Horizons, "It has a heart. I flew nine and a half years, looked at it for an afternoon, and it has a heart.", "last week", 702000, 211000, ["pluto"]),
        new(Hubble, "Took this for my birthday. It is a hill of cold gas three light-years high, being rude to its own stars.", "4 h", 266000, 71000, ["mystic"]),
        new(Ginny, "Percy drives past, does not wave.", "9 h", 98100, 12400, ["mars-heli"], null, new Reply(Percy, "I waved. You were looking at the ground.", "9 h")),
        new(Lro, "Neighbors are up.", "just now", 541000, 120000, ["earthrise"]),
        new(Juno, "Close-up of the big one. Wider than your whole address. It has been raining there since before you had telescopes.", "3 d", 189000, 40100, ["jupiter-spot"]),
    ];

    public IReadOnlyList<Member> Members { get; } = [Juno, Curiosity, Voyager, Webb, Percy, Hubble, Horizons, Sdo, Ginny, Lro, Cassini];
    public IReadOnlyList<Member> Suggested { get; } = [Horizons, Sdo, Lro];
    public IReadOnlyList<Trend> Trends { get; } = [new("Perijove", "Juno is close again"), new("Holes in my shoes", "Trending on Mars"), new("Has a heart", "Pluto, every July"), new("Humming", "Interstellar, 1 member talking")];
    public IReadOnlyList<Note> Notes { get; } =
    [
        new(Voyager, "heart", "liked something you posted in 1998", "just arrived", true), new(Curiosity, "repeat-2", "echoed your photo of a rock", "12 min", true), new(Webb, "message-circle", "answered: “That is not a galaxy, that is a thumb.”", "1 h", true),
        new(Hubble, "user", "follows you, and has for a while", "3 h", false), new(Percy, "heart", "liked your photo of a different rock", "5 h", false), new(Juno, "message-circle", "answered: “Back in fifty-three days.”", "yesterday", false), new(Lro, "repeat-2", "echoed your roof", "Monday", false),
    ];
    public IReadOnlyList<Dish> Dishes { get; } =
    [
        new("Goldstone", "Juno", [4, 6, 5, 8, 7, 9, 8, 11, 10, 12, 11, 13], "120 kb/s"), new("Madrid", "Voyager 1", [2, 1, 2, 1, 3, 1, 2, 1, 1, 2, 1, 2], "160 bit/s"), new("Canberra", "Webb", [9, 12, 11, 14, 13, 15, 14, 12, 15, 16, 14, 17], "28 Mb/s"),
    ];

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Place), nameof(IsHome), nameof(IsExplore), nameof(IsNotes), nameof(IsSaved), nameof(IsProfile))] private int _page;
    /// <summary>The place in the menu. A profile is not in it.</summary>
    public int Place { get => Page < 4 ? Page : -1; set { if (value >= 0) Page = value; } }
    public bool IsHome => Page == 0;
    public bool IsExplore => Page == 1;
    public bool IsNotes => Page == 2;
    public bool IsSaved => Page == 3;
    public bool IsProfile => Page == 4;
    partial void OnPageChanged(int value) { if (value == 3) RefreshSaved(); if (value == 2) Unread = 0; if (value >= 0 && value < 4) Moved?.Invoke(); }

    [ObservableProperty] private int _unread = 3;
    [ObservableProperty] private Member _profile = Juno;
    public IReadOnlyList<Post> ProfilePosts => [.. Posts.Where(p => p.By == Profile)];
    partial void OnProfileChanged(Member value) => OnPropertyChanged(nameof(ProfilePosts));
    public ObservableCollection<Post> Saved { get; } = [];
    public bool HasNoSaved => Saved.Count == 0;
    private void RefreshSaved() { Saved.Clear(); foreach (var post in Posts.Where(p => p.IsSaved)) Saved.Add(post); OnPropertyChanged(nameof(HasNoSaved)); }
    public IReadOnlyList<Tile> Tiles => [.. Posts.SelectMany(p => p.Photos.Select(photo => new Tile(photo, p)))];

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Shown))] private int _tab;
    public IReadOnlyList<Post> Shown => Tab switch { 1 => [.. Posts.Where(p => p.By.IsFollowed || p.By == Me)], 2 => [.. Posts.Where(p => p.By.Light < M(20))], _ => [.. Posts] };

    [ObservableProperty, NotifyPropertyChangedFor(nameof(DraftLeft), nameof(DraftShare)), NotifyCanExecuteChangedFor(nameof(TransmitCommand))] private string _draft = "";
    public int DraftLeft => 200 - Draft.Length;
    public double DraftShare => Math.Min(100, Draft.Length / 2d);
    private bool CanTransmit => Draft.Trim().Length > 0 && Draft.Length <= 200;

    [ObservableProperty] private bool _isDark;
    partial void OnIsDarkChanged(bool value) { if (Application.Current is { } app) app.RequestedThemeVariant = value ? ThemeVariant.Dark : ThemeVariant.Light; }

    public event Action<string>? Said;
    public event Action? Moved;

    [RelayCommand(CanExecute = nameof(CanTransmit))]
    private void Transmit()
    {
        var post = new Post(Me, Draft.Trim(), "now", 0, 0) { IsTravelling = true }; Draft = ""; Posts.Insert(0, post); Tab = 0; OnPropertyChanged(nameof(Shown));
        // It travels for four seconds, which gets it about three times as far as the Moon.
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
        timer.Tick += (_, _) => { post.Travelled += 1; if (post.Travelled < 100) return; timer.Stop(); post.IsTravelling = false; Said?.Invoke("Out past the Moon. Voyager reads it tomorrow."); };
        timer.Start();
    }

    [RelayCommand] private void Like(Post post) { if (post.IsLiked && post.By.Light.TotalMinutes > 1) Said?.Invoke($"{post.By.Name} will feel that in {post.By.LightText}"); }
    [RelayCommand] private void Echo(Post post) { if (post.IsEchoed) Said?.Invoke("Echoed to everyone who listens to you"); }
    [RelayCommand] private void Save(Post post) { if (IsSaved) RefreshSaved(); }
    [RelayCommand] private void Follow(Member member) { member.IsFollowed = !member.IsFollowed; if (Tab == 1) OnPropertyChanged(nameof(Shown)); }
    [RelayCommand] private void Visit(Member member) { if (member == Me) return; Profile = member; Page = 4; Moved?.Invoke(); }

    [ObservableProperty] private bool _isTalking;
    [ObservableProperty] private Post? _talk;
    [ObservableProperty] private string _answer = "";
    [RelayCommand] private void Discuss(Post post) { Talk = post; IsTalking = true; }
    [RelayCommand] private void SendAnswer() { if (Talk is null || Answer.Trim().Length == 0) return; Talk.Answer(new Reply(Me, Answer.Trim(), "now")); Answer = ""; }

    [ObservableProperty] private bool _isLooking;
    [ObservableProperty] private Post? _looking;
    [ObservableProperty] private int _lookingAt;
    [RelayCommand] private void Look(Post post) { Looking = post; LookingAt = 0; IsLooking = true; }
    [RelayCommand] private void LookSecond(Post post) { Looking = post; LookingAt = 1; IsLooking = true; }

    public Feed() { foreach (var member in new[] { Juno, Curiosity, Voyager, Webb, Percy }) member.IsFollowed = true; Posts[2].IsSaved = Posts[5].IsSaved = true; Posts[0].IsLiked = true; Talk = Looking = Posts[0]; }
}
