using System.Diagnostics;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gallery;

namespace Backbeat;

public sealed partial class Step(int index) : ObservableObject
{
    public int Index { get; } = index;
    public bool IsRed => Index < 4;
    public bool IsOrange => Index is >= 4 and < 8;
    public bool IsYellow => Index is >= 8 and < 12;
    public bool IsWhite => Index >= 12;
    [ObservableProperty] private bool _isOn;
    [ObservableProperty] private bool _isNow;
    /// <summary>How hard it is hit, from 0 to 100.</summary>
    [ObservableProperty] private double _force = 80;
    public string Label => $"Step {Index + 1}";
}

public sealed partial class Track(string name, string sound, double tune, double decay, double volume) : ObservableObject
{
    public string Name { get; } = name;
    public string Sound { get; } = sound;
    public IReadOnlyList<Step> Steps { get; } = [.. Enumerable.Range(0, 16).Select(i => new Step(i))];
    [ObservableProperty] private double _tune = tune;
    [ObservableProperty] private double _decay = decay;
    [ObservableProperty] private double _volume = volume;
    [ObservableProperty] private bool _isMuted;
    [ObservableProperty] private bool _isSolo;
    [ObservableProperty] private bool _isChosen;
    /// <summary>What the meter shows. It falls back by itself.</summary>
    [ObservableProperty] private double _level;
    public string Print() => string.Concat(Steps.Select(s => !s.IsOn ? '.' : s.Force > 90 ? 'X' : s.Force < 60 ? 'o' : 'x'));
    public void Read(string line) { for (var i = 0; i < 16; i++) { Steps[i].IsOn = line[i] != '.'; Steps[i].Force = line[i] switch { 'X' => 100, 'o' => 45, _ => 80 }; } }
}

public sealed record Groove(string Name, double Tempo, double Swing, string[] Lines) { public override string ToString() => Name; }

public sealed partial class Machine : ObservableObject
{
    public IReadOnlyList<Track> Tracks { get; } =
    [
        new("Kick", "kick", 50, 55, 92), new("Snare", "snare", 50, 50, 78), new("Clap", "clap", 50, 50, 66), new("Tom", "tom", 50, 50, 74),
        new("Rim", "rim", 50, 50, 62), new("Closed hat", "closed", 50, 50, 64), new("Open hat", "open", 50, 45, 56), new("Cowbell", "cowbell", 50, 40, 50),
    ];
    public IReadOnlyList<Groove> Grooves { get; } =
    [
        new("Rainy Sunday", 92, 34, ["X..x..x...x.....", "....X..o....X..o", "............x...", "..............x.", "...o......o.....", "x.xxx.x.x.xxx.x.", "......x.......x.", "................"]),
        new("Night bus", 124, 0, ["X...X...X...X...", "................", "....X.......X..o", ".............x.x", "...x..x....x..x.", "x.o.x.o.x.o.x.o.", "..x...x...x...x.", "................"]),
        new("Cowbell, more of it", 112, 12, ["X.....x.X.......", "....X.......X...", "....x.......x...", "..........x.x.x.", "................", "x.x.x.x.x.x.x.x.", "................", "x..x..x.x.x..x.x"]),
        new("Kitchen samba", 104, 18, ["X..xX..xX..xX..x", "................", "................", "x.....x...x..x.x", "x..x..x...x..x..", "xoxxxoxxxoxxxoxx", "....x.......x...", "x.x...x.x...x..."]),
    ];

    [ObservableProperty, NotifyPropertyChangedFor(nameof(TempoText))] private double _tempo = 92;
    [ObservableProperty] private double _swing;
    [ObservableProperty] private double _volume = 80;
    [ObservableProperty] private Groove? _groove;
    [ObservableProperty] private bool _isPlaying;
    [ObservableProperty] private int _now = -1;
    [ObservableProperty] private int _slot;
    [ObservableProperty] private Track _chosen;
    [ObservableProperty] private string _message = "Press play, or space";
    public string TempoText => $"{Tempo:0}";
    /// <summary>How loud the last steps were, for the picture on the display.</summary>
    public double[] Wave { get; } = new double[64];
    /// <summary>The pattern is another one.</summary>
    public event Action? Drawn;
    /// <summary>The sound moved on. This happens thirty times a second.</summary>
    public event Action? Moved;
    public event Action<string>? Said;

    private readonly string[][] _slots = new string[4][];
    private readonly Stack<string[]> _undo = new();
    private readonly DispatcherTimer _clock = new(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) };
    private readonly Stopwatch _watch = new();
    private readonly Queue<(double At, int Step)> _coming = new();
    private double _next; private int _step;

    public Machine()
    {
        for (var i = 0; i < 4; i++) _slots[i] = Grooves[i].Lines;
        _chosen = Tracks[0]; Tracks[0].IsChosen = true; _groove = Grooves[0]; Load(Grooves[0]); _clock.Tick += (_, _) => Tick();
    }

    private string[] Print() => [.. Tracks.Select(t => t.Print())];
    private void Read(string[] lines) { for (var i = 0; i < Tracks.Count; i++) Tracks[i].Read(lines[i]); Drawn?.Invoke(); }
    private void Load(Groove groove) { Read(groove.Lines); Tempo = groove.Tempo; Swing = groove.Swing; }
    /// <summary>Keeps the pattern as it is now, for undo.</summary>
    public void Remember() { _undo.Push(Print()); UndoCommand.NotifyCanExecuteChanged(); }
    partial void OnGrooveChanged(Groove? value) { if (value is null) return; Remember(); Load(value); Message = value.Name; }
    partial void OnSlotChanged(int oldValue, int newValue) { if (newValue < 0) return; if (oldValue >= 0) _slots[oldValue] = Print(); Read(_slots[newValue]); Message = $"Pattern {"ABCD"[newValue]}"; }
    partial void OnChosenChanged(Track? oldValue, Track newValue) { if (oldValue is not null) oldValue.IsChosen = false; newValue.IsChosen = true; }

    [RelayCommand] private void Choose(Track track) { Chosen = track; Hit(track, 80, 0); track.Level = 80; if (!IsPlaying) _clock.Start(); }
    [RelayCommand(CanExecute = nameof(CanUndo))] private void Undo() { Read(_undo.Pop()); Message = "Back one step"; UndoCommand.NotifyCanExecuteChanged(); }
    private bool CanUndo => _undo.Count > 0;
    [RelayCommand] private void Clear() { Remember(); foreach (var track in Tracks) track.Read("................"); Message = "Empty. Your turn"; }
    [RelayCommand] private void ClearTrack() { Remember(); Chosen.Read("................"); Message = $"{Chosen.Name} is empty"; }
    [RelayCommand]
    private void Surprise()
    {
        Remember(); var dice = new Random(); double[] often = [.3, .12, .1, .14, .16, .6, .14, .12];
        for (var t = 0; t < Tracks.Count; t++) Tracks[t].Read(string.Concat(Enumerable.Range(0, 16).Select(i => { var chance = often[t] * (i % 4 == 0 ? 1.7 : i % 2 == 0 ? 1.1 : .7); if (t == 1 && i is 4 or 12) chance = t == 1 ? .95 : chance; return dice.NextDouble() < chance ? "Xxxo"[dice.Next(4)] : '.'; })));
        Message = "Never heard before";
    }
    [RelayCommand] private void Shift(string by) { Remember(); var n = int.Parse(by); foreach (var track in Tracks) { var line = track.Print(); track.Read(string.Concat(Enumerable.Range(0, 16).Select(i => line[(i - n + 16) % 16]))); } }
    [RelayCommand] private void ResetKit() { foreach (var track in Tracks) { track.Tune = track.Decay = 50; track.IsMuted = track.IsSolo = false; } Message = "Knobs back in the middle"; }
    [RelayCommand] private void Save() => Said?.Invoke("This is a demo. The beat stays until you close the page");

    [RelayCommand]
    private void Play()
    {
        IsPlaying = !IsPlaying;
        if (IsPlaying) { _step = 0; _next = 0.05; _coming.Clear(); _watch.Restart(); _clock.Start(); Message = Groove?.Name ?? "Playing"; }
        else { _watch.Stop(); Show(-1); }
    }

    private void Tick()
    {
        if (IsPlaying)
        {
            // The steps of the next sixth of a second are handed to the sound card, which has a better clock than a window.
            var now = _watch.Elapsed.TotalSeconds; var length = 60 / Tempo / 4;
            if (_next < now - .5) _next = now;
            while (_next < now + .16)
            {
                var at = _next + (_step % 2 == 1 ? length * Swing / 100 * .66 : 0); foreach (var track in Tracks) if (track.Steps[_step].IsOn) Hit(track, track.Steps[_step].Force, Math.Max(0, at - _watch.Elapsed.TotalSeconds));
                _coming.Enqueue((at, _step)); _step = (_step + 1) % 16; _next += length;
            }
            while (_coming.TryPeek(out var next) && next.At <= now) { _coming.Dequeue(); Show(next.Step); }
        }
        var loud = 0d;
        foreach (var track in Tracks) { if (track.Level > 0) track.Level = track.Level < 1 ? 0 : track.Level * .74; loud = Math.Max(loud, track.Level * (track.Sound == "kick" ? 1 : .75)); }
        Array.Copy(Wave, 1, Wave, 0, Wave.Length - 1); Wave[^1] = loud / 100; Moved?.Invoke();
        if (!IsPlaying && Wave.All(w => w < .01)) _clock.Stop();
    }

    private bool IsHeard(Track track) => !track.IsMuted && (track.IsSolo || !Tracks.Any(t => t.IsSolo));
    private void Hit(Track track, double force, double wait)
    {
        if (IsHeard(track)) Platform.PlayDrum?.Invoke(track.Sound, force / 100 * track.Volume / 100 * Volume / 100, Math.Pow(2, (track.Tune - 50) / 50), Math.Pow(2, (track.Decay - 50) / 28), wait);
    }

    private void Show(int step)
    {
        foreach (var track in Tracks) { if (Now >= 0) track.Steps[Now].IsNow = false; if (step < 0) continue; track.Steps[step].IsNow = true; if (track.Steps[step].IsOn && IsHeard(track)) track.Level = track.Steps[step].Force * track.Volume / 100; }
        Now = step;
    }
}
