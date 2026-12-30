namespace Millwork.Primitives;

/// <summary>Where controls that mark today get the date, so that a test can fix it.</summary>
internal static class Clock
{
    internal static Func<DateTime> Source { get; set; } = () => DateTime.Now;

    internal static DateTime Now => Source();

    internal static DateTime Today => Source().Date;
}
