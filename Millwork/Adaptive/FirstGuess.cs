using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace Millwork.Adaptive;

/// <summary>
/// What a window most likely has before anybody has touched it. Every later pointer event says it for certain. Without
/// this, controls on a phone would start at the size for a mouse and grow after the first tap.
/// </summary>
internal static partial class FirstGuess
{
    public static InputMode InputMode { get; } = IsTouch() ? InputMode.Touch : InputMode.Pointer;

    private static bool IsTouch()
    {
        if (OperatingSystem.IsAndroid() || (OperatingSystem.IsIOS() && !OperatingSystem.IsMacCatalyst())) return true;
        if (!OperatingSystem.IsBrowser()) return false;
        // A laptop with a touch screen says "fine", because it has a mouse or a trackpad too.
        try { using var answer = MatchMedia("(pointer: coarse)"); return answer.GetPropertyAsBoolean("matches"); }
        catch (Exception problem) when (problem is JSException or PlatformNotSupportedException or InvalidOperationException) { return false; }
    }

    [SupportedOSPlatform("browser")]
    [JSImport("globalThis.matchMedia")]
    private static partial JSObject MatchMedia(string query);
}
