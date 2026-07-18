using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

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
    [return: MarshalAs(UnmanagedType.Bool)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("dwmapi.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial bool DwmSetWindowAttribute(IntPtr hwnd, int attr,
        [MarshalAs(UnmanagedType.Bool)] ref bool attrValue, int attrSize);

    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial void DefWindowProcW(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("uxtheme.dll", StringMarshalling = StringMarshalling.Utf16, EntryPoint = "#133")]
    private static partial void AllowDarkModeForWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool allow);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("uxtheme.dll", StringMarshalling = StringMarshalling.Utf16, EntryPoint = "#135")]
    private static partial void SetPreferredAppMode(int appMode);

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("uxtheme.dll", StringMarshalling = StringMarshalling.Utf16, EntryPoint = "#136")]
    private static partial void FlushMenuThemes();

    [SuppressGCTransition]
    [return: MarshalAs(UnmanagedType.Bool)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("uxtheme.dll", StringMarshalling = StringMarshalling.Utf16, EntryPoint = "#138")]
    private static partial bool GetSystemIsUseDarkMode();

    [SuppressGCTransition]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("comctl32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial void SetWindowSubclass(IntPtr hwnd, SubclassProcDelegate pfnSubclass, uint uIdSubclass,
        IntPtr dwRefData);

    [UnmanagedCallConv(CallConvs = [typeof(CallConvStdcall)])]
    [LibraryImport("comctl32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial IntPtr DefSubclassProc(IntPtr hwnd, uint uMsg, IntPtr wParam, IntPtr lParam);

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate IntPtr SubclassProcDelegate(IntPtr hwnd, uint uMsg, IntPtr wParam, IntPtr lParam);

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
        DefWindowProcW(hwnd, 0x0086, 0, 0);
        DefWindowProcW(hwnd, 0x0086, 1, 0);
    }

    #endregion

    public static class SystemThemeWatcher
    {
        public static void Watch(IntPtr hwnd)
        {
            if (hwnd == 0) throw new ArgumentNullException(nameof(hwnd));

            SyncWindowThemeMode(hwnd, GetSystemIsUseDarkMode());
            SetWindowSubclass(hwnd, SubclassProc, 0x1001, 0);
        }

        private static bool _lastDarkMode;

        private static IntPtr SubclassProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg == 0x001A && Marshal.PtrToStringUni(lParam) == "ImmersiveColorSet")
            {
                var current = GetSystemIsUseDarkMode();
                if (current != _lastDarkMode)
                    SyncWindowThemeMode(hwnd, _lastDarkMode = current);
            }

            return DefSubclassProc(hwnd, msg, wParam, lParam);
        }
    }
}