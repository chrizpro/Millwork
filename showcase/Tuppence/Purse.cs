using System.Collections.ObjectModel;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;

namespace Tuppence;

public sealed partial class Person(string name, string color) : ObservableObject
{
    public string Name { get; } = name;
    public string Initial => Name[..1];
    public IBrush Color { get; } = new SolidColorBrush(Avalonia.Media.Color.Parse(color));
    [ObservableProperty] private bool _isChosen;
}
public sealed record Move(string Icon, string Name, string When, double Amount)
{
    public bool IsIn => Amount > 0;
    public string AmountText => $"{(Amount > 0 ? "+" : "")}{Purse.Money(Amount)}";
}
public sealed partial class Jar(string name, double goal, double saved, string ink, string second) : ObservableObject
{
    public string Name { get; } = name;
    public double Goal { get; } = goal;
    public IBrush Ink { get; } = new SolidColorBrush(Color.Parse(ink));
    public IBrush Second { get; } = new SolidColorBrush(Color.Parse(second));
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Part), nameof(Line))] private double _saved = saved;
    public double Part => Saved / Goal;
    public string Line => Saved >= Goal ? "All printed. Go and get it" : $"{Purse.Money(Goal - Saved)} to go of {Purse.Money(Goal)}";
}
public sealed partial class Job(string name, string icon, double pay, string who) : ObservableObject
{
    public string Name { get; } = name;
    public string Icon { get; } = icon;
    public double Pay { get; } = pay;
    public string Who { get; } = who;
    public string PayText => Purse.Money(Pay);
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Line), nameof(IsOpen))] private int _state;
    public bool IsOpen => State == 0;
    public string Line => State switch { 0 => $"{Who} asked", 1 => $"{Who} is having a look", _ => $"{Who} paid you" };
}

public sealed partial class Purse : ObservableObject
{
    public static string Money(double amount) { var size = Math.Abs(amount); return (amount < 0 ? "−" : "") + (size < 1 && size > 0 ? $"{size * 100:0}p" : size % 1 == 0 ? $"£{size:0}" : $"£{size:0.00}"); }

    [ObservableProperty] private double _balance = 23.42;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsMoney), nameof(IsJars), nameof(IsJobs))] private int _page;
    public bool IsMoney => Page == 0;
    public bool IsJars => Page == 1;
    public bool IsJobs => Page == 2;
    public event Action<string>? Said;

    public ObservableCollection<Move> Moves { get; } = [new("candy", "Corner shop", "This morning", -.85), new("gift", "Grandad", "Yesterday, “for being you”", 5), new("bus", "Bus to swimming", "Yesterday", -1.2), new("sparkles", "Pocket money", "Friday", 4), new("book-open", "Comic", "Thursday", -3.5), new("dog", "Walked Biscuit", "Wednesday", 1.5)];
    public IReadOnlyList<MeterItem> Went { get; } = [new("Sweets", 3.4, Brush("#D6337C")), new("Comics", 3.5, Brush("#0E7C7B")), new("Bus", 2.4, Brush("#7A4FBF")), new("Presents", 6, Brush("#E8932A"))];
    private static IBrush Brush(string color) => new SolidColorBrush(Color.Parse(color));

    public IReadOnlyList<Person> People { get; } = [new("Otis", "#F5B8D0"), new("Mum", "#B9E3D2"), new("Priya", "#F7D58A"), new("Grandad", "#C9BDEB"), new("Dad", "#F3B79B")];
    [ObservableProperty, NotifyPropertyChangedFor(nameof(SendTitle), nameof(CanSend), nameof(SlideText))] private Person? _to;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Typed), nameof(CanSend), nameof(SlideText), nameof(LeftText))] private int _pence;
    [ObservableProperty] private bool _isSending;
    public string SendTitle => To is null ? "Who is it for?" : $"To {To.Name}";
    public string Typed => $"£{Pence / 100}.{Pence % 100:00}";
    public bool CanSend => To is not null && Pence > 0 && Pence <= Math.Round(Balance * 100);
    public string SlideText => To is null ? "Choose a person" : Pence == 0 ? "Type an amount" : CanSend ? $"Slide to send {Money(Pence / 100d)}" : "More than you have";
    public string LeftText => $"{Money(Math.Max(0, Balance - Pence / 100d))} stays with you";
    [RelayCommand] private void Send() { Choose(People[0]); Pence = 0; IsSending = true; }
    [RelayCommand] private void Choose(Person person) { foreach (var one in People) one.IsChosen = one == person; To = person; }
    [RelayCommand] private void Press(string key) => Pence = key switch { "back" => Pence / 10, "00" => Pence < 1000 ? Pence * 100 : Pence, _ => Pence < 10000 ? Pence * 10 + int.Parse(key) : Pence };
    [RelayCommand]
    private void Sent()
    {
        if (!CanSend) return; var amount = Pence / 100d; var to = To!.Name; IsSending = false; Pay(-amount); Moves.Insert(0, new("send", to, "Just now", -amount)); Said?.Invoke($"{to} has your {Money(amount)}");
    }
    private void Pay(double amount) => Balance = Math.Round(Balance + amount, 2);

    public IReadOnlyList<Jar> Jars { get; } = [new("Bike with a bell", 85, 61.5, "#D6337C", "#0E7C7B"), new("Rabbit hutch", 40, 14, "#0E7C7B", "#7A4FBF"), new("Mum's birthday", 12, 10.5, "#E8932A", "#D6337C")];
    [ObservableProperty] private Jar _jar;
    [ObservableProperty] private bool _isFilling;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(PutText), nameof(PutPrinted), nameof(PutLine))] private double _put = 2;
    public double MostToPut => Math.Max(.5, Math.Floor(Math.Min(Balance, Jar.Goal - Jar.Saved) * 2) / 2);
    public string PutText => $"Put {Money(Put)} in";
    public double PutPrinted => (Jar.Saved + Put) / Jar.Goal;
    public string PutLine => Jar.Saved + Put >= Jar.Goal ? "That is the whole thing" : $"Then {Money(Jar.Goal - Jar.Saved - Put)} to go";
    [RelayCommand] private void Fill(Jar jar) { if (jar.Saved >= jar.Goal) { Said?.Invoke("That one is ready to spend"); return; } Jar = jar; OnPropertyChanged(nameof(MostToPut)); Put = Math.Min(2, MostToPut); OnPropertyChanged(nameof(PutPrinted)); OnPropertyChanged(nameof(PutLine)); IsFilling = true; }
    [RelayCommand] private void PutIn() { IsFilling = false; Jar.Saved += Put; Pay(-Put); Moves.Insert(0, new("piggy-bank", Jar.Name, "Just now", -Put)); Said?.Invoke(Jar.Saved >= Jar.Goal ? $"{Jar.Name}: all of it is there" : $"{Money(Put)} went into the jar"); }

    public IReadOnlyList<Job> Jobs { get; } = [new("Walk Biscuit", "dog", 1.5, "Dad"), new("Empty the dishwasher", "utensils", .8, "Mum"), new("Water the tomatoes", "flower-2", .5, "Grandad"), new("Read to Otis", "book-open", 1, "Mum"), new("Find the other sock", "footprints", .2, "Dad")];
    public string JobsTitle { get { var open = Jobs.Where(j => j.IsOpen).Sum(j => j.Pay); return open == 0 ? "All done. Go outside" : $"{Money(open)} to earn"; } }
    [RelayCommand]
    private void Done(Job job)
    {
        job.State = 1; OnPropertyChanged(nameof(JobsTitle));
        DispatcherTimer.RunOnce(() => { job.State = 2; Pay(job.Pay); Moves.Insert(0, new(job.Icon, job.Name, "Just now", job.Pay)); Said?.Invoke($"{job.Who} paid you {Money(job.Pay)}"); }, TimeSpan.FromSeconds(2.2));
    }
    public Purse() => _jar = Jars[0];
}
