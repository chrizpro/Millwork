using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Mislaid.Walk;

public static class Shots
{
    public static int Take(string[] args)
    {
        Directory.CreateDirectory(args[0]); var failed = 0;
        var pages = args[1] == "all" ? new ViewModels.ShellViewModel().Pages.Select(p => p.Key).ToArray() : args[1].Split(',');
        var size = args[2].Split('x').Select(double.Parse).ToArray(); var options = args[3..];
        foreach (var page in pages)
        {
            try
            {
                using var visitor = new Visitor(page, size[0], size[1]);
                visitor.Model.IsNight = options.Contains("night"); visitor.Model.IsMirrored = options.Contains("rtl"); visitor.Model.IsTouch = options.Contains("touch"); visitor.Model.IsBookOpen = options.Contains("book");
                visitor.Wait(500);
                if (options.Contains("full") && visitor.All<ScrollViewer>().FirstOrDefault(s => s.Classes.Contains("page")) is { } scroller) { visitor.Window.Height = Math.Min(7000, visitor.Window.Height + scroller.Extent.Height - scroller.Viewport.Height); visitor.Wait(200); }
                visitor.Save(Path.Combine(args[0], $"{page}-{size[0]}{string.Concat(options.Select(o => "-" + o))}.png"));
            }
            catch (Exception problem) { failed++; Console.WriteLine($"{page}: {problem}"); }
        }
        foreach (var line in Visitor.Complaints) Console.WriteLine(line);
        return failed;
    }
}
