using System.Reflection;
using Avalonia.Controls;
using Mislaid.Data;

namespace Mislaid.Walk;

[AttributeUsage(AttributeTargets.Method)] public sealed class WalkAttribute(string page, double width = 1360, double height = 900) : Attribute { public string Page => page; public double Width => width; public double Height => height; }

public static partial class Walks
{
    private static int _wrong;

    public static int Run(string[] args)
    {
        var part = args.FirstOrDefault() ?? ""; var folder = args.Skip(1).FirstOrDefault(); if (folder is not null) Directory.CreateDirectory(folder);
        var walks = typeof(Walks).GetMethods(BindingFlags.Static | BindingFlags.NonPublic).Where(m => m.GetCustomAttribute<WalkAttribute>() is not null && (m.Name.Contains(part, StringComparison.OrdinalIgnoreCase) || m.GetCustomAttribute<WalkAttribute>()!.Page == part)).ToArray(); var bad = 0;
        foreach (var walk in walks)
        {
            var about = walk.GetCustomAttribute<WalkAttribute>()!; _wrong = 0; Visitor.Complaints.Clear(); DayBook.Entries.Clear(); Visitor? visitor = null;
            try { visitor = new Visitor(about.Page, about.Width, about.Height); visitor.Wait(120); walk.Invoke(null, [visitor]); }
            catch (Exception problem) { var cause = problem is TargetInvocationException { InnerException: { } inner } ? inner : problem; _wrong++; Console.WriteLine($"  {cause.GetType().Name}: {cause.Message}\n{string.Join('\n', (cause.StackTrace ?? "").Split('\n').Take(6))}"); }
            try { if (folder is not null) visitor?.Save(Path.Combine(folder, walk.Name + ".png")); } catch { }
            foreach (var line in Visitor.Complaints) { _wrong++; Console.WriteLine($"  {line}"); }
            Console.WriteLine($"{(_wrong == 0 ? "ok   " : "WRONG")} {walk.Name}"); if (_wrong > 0) bad++;
            visitor?.Dispose();
        }
        Console.WriteLine($"{walks.Length - bad} of {walks.Length} walks went well.");
        return bad;
    }

    private static void Expect(bool holds, string what) { if (holds) return; _wrong++; Console.WriteLine($"  Expected: {what}"); }
    private static void Same<T>(T wanted, T got, string what) => Expect(EqualityComparer<T>.Default.Equals(wanted, got), $"{what} to be {wanted}, and it is {got}");
    private static void Noted(string who, string part) => Expect(DayBook.Has(who, part), $"“{who}: {part}” in the day book. It says: {string.Join(" | ", DayBook.Entries.Where(e => e.Who == who).Select(e => e.What).Take(4))}");
}
