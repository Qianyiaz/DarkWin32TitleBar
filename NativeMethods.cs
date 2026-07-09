using System.Runtime.InteropServices;
using System.Runtime.Versioning;

#pragma warning disable CA1416

/// <summary>
///     Native methods for interacting with Windows APIs related to window theming and dark mode.
///     API support is limited to Windows 10 version 17763 and later.
/// </summary>
[UnsupportedOSPlatform("windows")]
[SupportedOSPlatform("windows10.0.17763")]
public static partial class NativeMethods
{
    static NativeMethods() => SetPreferredAppMode(1); // AllowDark

    #region Windows API Imports

    [SuppressGCTransition]
    [LibraryImport("dwmapi.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DwmSetWindowAttribute(IntPtr hwnd, int attr,
        [MarshalAs(UnmanagedType.Bool)] ref bool attrValue, int attrSize);

    [SuppressGCTransition]
    [LibraryImport("user32.dll")]
    private static partial void DefWindowProcW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [SuppressGCTransition]
    [LibraryImport("uxtheme.dll", EntryPoint = "#133")]
    private static partial void AllowDarkModeForWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool allow);

    [SuppressGCTransition]
    [LibraryImport("uxtheme.dll", EntryPoint = "#135")]
    private static partial void SetPreferredAppMode(int appMode);

    [SuppressGCTransition]
    [LibraryImport("uxtheme.dll", EntryPoint = "#136")]
    private static partial void FlushMenuThemes();

    [SuppressGCTransition]
    [LibraryImport("comctl32.dll")]
    internal static partial void SetWindowSubclass(IntPtr hWnd, SubclassProcDelegate pfnSubclass, uint uIdSubclass,
        IntPtr dwRefData);

    [LibraryImport("comctl32.dll")]
    internal static partial IntPtr DefSubclassProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    internal delegate IntPtr SubclassProcDelegate(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam,
        uint uIdSubclass,
        IntPtr dwRefData);

    #endregion

    #region Public Methods

    public static void SyncWindowThemeMode(IntPtr hwnd, bool isDarkMode)
    {
        // Window
        AllowDarkModeForWindow(hwnd, isDarkMode);
        if (DwmSetWindowAttribute(hwnd, 20, ref isDarkMode, sizeof(int)))
            DwmSetWindowAttribute(hwnd, 19, ref isDarkMode, sizeof(int));

        // Menu
        FlushMenuThemes();

        // Apply Dark Window Style Form (https://github.com/godotengine/godot/issues/65492#issuecomment-1347391733)
        DefWindowProcW(hwnd, 0x0086, 0, IntPtr.Zero);
        DefWindowProcW(hwnd, 0x0086, 1, IntPtr.Zero);
    }

    #endregion
}