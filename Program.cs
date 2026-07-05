using Microsoft.Win32;
using Silk.NET.Maths;
using Silk.NET.OpenGLES;
using Silk.NET.Windowing;
using Silk.NET.Windowing.Glfw;

GlfwWindowing.Use(); // https://dotnet.github.io/Silk.NET/docs/hlu/troubleshooting
var window = Window.Create(WindowOptions.Default with
{
    Size = new Vector2D<int>(800, 450),
    API = GraphicsAPI.Default,
    Title = "MainWindow",
    IsEventDriven = true,
    VSync = true
});

GL? gl = null;
window.Load += () =>
{
    gl = window.CreateOpenGLES();

    if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
    {
#pragma warning disable CA1416
        var hwnd = window.Native!.Win32!.Value.Hwnd;
        NativeMethods.SyncWindowThemeMode(hwnd);

        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category == UserPreferenceCategory.General)
                NativeMethods.SyncWindowThemeMode(hwnd);
        };
#pragma warning restore CA1416
    }
};

window.Render += _ =>
    gl!.Clear(ClearBufferMask.ColorBufferBit);

window.Resize += size =>
    gl!.Viewport(0, 0, (uint)size.X, (uint)size.Y);

window.Closing += () => gl?.Dispose();

window.Run();