using Avalonia;
using Avalonia.Headless;
using Mislaid;
using Mislaid.Walk;

// Uses the app without a window, with a real pointer and keyboard.
//   Mislaid.Walk shots <folder> <page[,page...]|all> <width>x<height> [night] [full] [rtl] [touch]
//   Mislaid.Walk check [part of a walk's name] [folder for a picture after each walk]
using var session = HeadlessUnitTestSession.StartNew(typeof(Entry));
Environment.Exit(await session.Dispatch(() => args.FirstOrDefault() == "shots" ? Shots.Take(args[1..]) : Walks.Run(args.Skip(1).ToArray()), default));

public static class Entry
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseSkia().WithMislaidFonts().LogToTrace()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
