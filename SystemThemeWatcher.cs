using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Win32;

#pragma warning disable CA1416

[UnsupportedOSPlatform("windows")]
[SupportedOSPlatform("windows10.0.17763")]
public static class SystemThemeWatcher
{
    public static bool IsDarkMode =>
        (int)Registry.CurrentUser
            .OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
            ?.GetValue("AppsUseLightTheme")! != 1;

    public static void Watch(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) throw new ArgumentNullException(nameof(hwnd));

        NativeMethods.SyncWindowThemeMode(hwnd, IsDarkMode);
        NativeMethods.SetWindowSubclass(hwnd, SubclassProc, 0x1001, IntPtr.Zero);
    }

    public static unsafe void Watch(void* hwnd) => Watch((IntPtr)hwnd);

    private static IntPtr SubclassProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint uIdSubclass,
        IntPtr dwRefData)
    {
        if (msg != 0x001A) return NativeMethods.DefSubclassProc(hWnd, msg, wParam, lParam);
        var setting = Marshal.PtrToStringUni(lParam);
        if (setting == "ImmersiveColorSet")
            NativeMethods.SyncWindowThemeMode(hWnd, IsDarkMode);

        return NativeMethods.DefSubclassProc(hWnd, msg, wParam, lParam);
    }
}