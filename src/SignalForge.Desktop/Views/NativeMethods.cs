using System.Runtime.InteropServices;

namespace SignalForge.Desktop.Views;

/// <summary>
/// Win32 interop used for window chrome that WPF does not expose.
/// </summary>
internal static partial class NativeMethods
{
    /// <summary>
    /// DWMWA_USE_IMMERSIVE_DARK_MODE. Documented value 20 applies to Windows 10 20H1 (build 19041)
    /// and later; builds 17763–18363 used the undocumented value 19.
    /// </summary>
    private const int DwmUseImmersiveDarkMode = 20;
    private const int DwmUseImmersiveDarkModeBefore20H1 = 19;
    private const int Windows10Build20H1 = 19041;

    /// <summary>
    /// Asks the Desktop Window Manager to draw the non-client area (title bar and borders)
    /// with the dark system theme so it matches the application.
    /// </summary>
    /// <param name="windowHandle">The top-level window handle.</param>
    /// <returns><see langword="true"/> if the attribute was applied.</returns>
    public static bool TryEnableDarkTitleBar(IntPtr windowHandle)
    {
        if (windowHandle == IntPtr.Zero || !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
        {
            return false;
        }

        int attribute = OperatingSystem.IsWindowsVersionAtLeast(10, 0, Windows10Build20H1)
            ? DwmUseImmersiveDarkMode
            : DwmUseImmersiveDarkModeBefore20H1;
        int enabled = 1;

        // HRESULT S_OK == 0. Failure is cosmetic only, so it is reported rather than thrown.
        return DwmSetWindowAttribute(windowHandle, attribute, ref enabled, sizeof(int)) == 0;
    }

    [DllImport("dwmapi.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
